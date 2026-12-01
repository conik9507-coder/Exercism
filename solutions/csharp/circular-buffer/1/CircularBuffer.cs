using System;

public class CircularBuffer<T>
{
    private readonly T[] _buffer;
    private int _head;  // індекс найстарішого елемента (звідки читаємо)
    private int _count; // кількість елементів у буфері

    public CircularBuffer(int capacity)
    {
        if (capacity < 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        _buffer = new T[capacity];
    }

    public T Read()
    {
        if (_count == 0)
            throw new InvalidOperationException("Буфер порожній.");

        T value = _buffer[_head];
        _buffer[_head] = default!;
        _head = (_head + 1) % _buffer.Length;
        _count--;

        return value;
    }

    public void Write(T value)
    {
        if (_count == _buffer.Length)
            throw new InvalidOperationException("Буфер заповнений.");

        int tail = (_head + _count) % _buffer.Length;
        _buffer[tail] = value;
        _count++;
    }

    public void Overwrite(T value)
    {
        if (_buffer.Length == 0)
            throw new InvalidOperationException("Буфер має нульову місткість.");

        if (_count == _buffer.Length)
        {
            // Буфер заповнений: замінюємо найстаріший елемент і зсуваємо голову
            _buffer[_head] = value;
            _head = (_head + 1) % _buffer.Length;
        }
        else
        {
            Write(value);
        }
    }

    public void Clear()
    {
        Array.Clear(_buffer, 0, _buffer.Length);
        _head = 0;
        _count = 0;
    }
}
