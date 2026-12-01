using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public static class ParallelLetterFrequency
{
    public static Task<Dictionary<char, int>> Calculate(IEnumerable<string> texts)
    {
        return Task.Run(() =>
        {
            var total = new ConcurrentDictionary<char, int>();

            Parallel.ForEach(texts, text =>
            {
                // локальний підрахунок для одного тексту, без блокувань
                var local = new Dictionary<char, int>();

                foreach (char ch in text)
                {
                    if (!char.IsLetter(ch))
                        continue;

                    char key = char.ToLowerInvariant(ch);
                    local[key] = local.GetValueOrDefault(key) + 1;
                }

                // один раз зливаємо результат у спільний словник
                foreach (var pair in local)
                    total.AddOrUpdate(pair.Key, pair.Value, (_, old) => old + pair.Value);
            });

            return total.ToDictionary(p => p.Key, p => p.Value);
        });
    }
}