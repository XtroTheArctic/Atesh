using Atesh.Collections.Specialized;

namespace Atesh;

public static class DictionaryExtensions
{
    public static IReadOnlyDictionary<TKey, TReadOnlyValue> AsReadOnly<TKey, TValue, TReadOnlyValue>(this IDictionary<TKey, TValue> This) where TValue : TReadOnlyValue where TKey : notnull => new ReadOnlyDictionaryWrapper<TKey, TValue, TReadOnlyValue>(This);
}