namespace Optional;

internal readonly struct ValueOptional<T>(T value) : IOptional<T> where T : notnull
{
    public IOptional<TResult> Select<TResult>(Func<T, TResult?> selector) =>
        Optional.OfNullable(selector(value));
    public IOptional<TResult> SelectOptional<TResult>(Func<T, IOptional<TResult>> selector) => selector(value);
    public IEnumerable<TResult> SelectMany<TResult>(Func<T, IEnumerable<TResult>> selector) => selector(value);

    public IOptional<T> Where(Func<T, bool> predicate) => predicate(value) ? this : new EmptyOptional<T>();
    
    public T Single() => value;
    public T SingleOrDefault(T defaultValue) => value;
    public IOptional<T> Or(IOptional<T> other) => this;

    public bool Any() => true;
    public bool Any(Func<T, bool> predicate) => predicate(value);

    public bool Contains(T? containsValue, IEqualityComparer<T?>? comparer) =>
        (comparer ?? EqualityComparer<T?>.Default).Equals(value, containsValue);

    public IEnumerable<T> AsEnumerable() => [value];
    public override int GetHashCode() => value.GetHashCode();
    public bool Equals(IOptional<T>? other) => other?.Contains(value) ?? false;
    public override bool Equals(object? obj) => obj is IOptional<T> other && Equals(other);
    
    public static implicit operator T(ValueOptional<T> optional) => optional.Single();
}