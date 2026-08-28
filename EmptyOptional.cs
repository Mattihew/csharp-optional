namespace Optional;

internal class EmptyOptional<T> : IOptional<T>
{
    public IOptional<TResult> Select<TResult>(Func<T, TResult?> selector) => new EmptyOptional<TResult>();

    public IOptional<TResult> SelectOptional<TResult>(Func<T, IOptional<TResult>> selector) =>
        new EmptyOptional<TResult>();

    public IOptional<T> Where(Func<T, bool> predicate) => this;

    public T Single() => throw new NullReferenceException();
    public T SingleOrDefault(T defaultValue) => defaultValue;
    public IOptional<T> Or(IOptional<T> other) => other;

    public bool Any() => false;
    public bool Any(Func<T, bool> predicate) => false;

    public bool Contains(T? value, IEqualityComparer<T?>? comparer) => value is null;

    public IEnumerable<T> AsEnumerable() => [];
    public override int GetHashCode() => 0;
    
    public static implicit operator T(EmptyOptional<T> optional) => optional.Single();
}