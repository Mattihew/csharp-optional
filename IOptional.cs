using System.Diagnostics.Contracts;

namespace Optional;

public interface IOptional<T>: IEquatable<IOptional<T>>
{
    [Pure]
    public IOptional<TResult> Select<TResult>(Func<T, TResult?> selector);

    [Pure]
    public IOptional<TResult> SelectOptional<TResult>(Func<T, IOptional<TResult>> selector);

    [Pure]
    public IEnumerable<TResult> SelectMany<TResult>(Func<T, IEnumerable<TResult>> selector);

    [Pure]
    public IOptional<T> Where(Func<T, bool> predicate);

    [Pure]
    public T Single();

    [Pure]
    public T SingleOrDefault(T defaultValue);

    [Pure]
    public IOptional<T> Or(IOptional<T> other);

    [Pure]
    public bool Any();

    [Pure]
    public bool Any(Func<T, bool> predicate);

    [Pure]
    public bool Contains(T? value, IEqualityComparer<T?>? comparer = null);

    [Pure]
    public IEnumerable<T> AsEnumerable();

    public static bool operator true(IOptional<T> o) => o.Any();
    public static bool operator false(IOptional<T> o) => !o.Any();
}

public static class Optional
{
    [Pure]
    public static IOptional<T> Of<T>(T value) where T : notnull => new ValueOptional<T>(value);

    [Pure]
    public static IOptional<T> Empty<T>() where T : notnull => new EmptyOptional<T>();

#pragma warning disable CS8714 // The type cannot be used as type parameter in the generic type or method. Nullability of type argument doesn't match 'notnull' constraint.
    [Pure]
    public static IOptional<T> OfNullable<T>(T? value) => value is not null ? Of(value) : Empty<T>();
#pragma warning restore CS8714 // The type cannot be used as type parameter in the generic type or method. Nullability of type argument doesn't match 'notnull' constraint.

    extension<T>(T? value)
    {
        [Pure]
        public IOptional<T> ToOptional() => OfNullable(value);
    }

    extension<T>(IEnumerable<IOptional<T>> list)
    {
        [Pure]
        public IEnumerable<T> WherePresent() => list.Where(o => o.Any()).Select(o => o.Single());
    }
}