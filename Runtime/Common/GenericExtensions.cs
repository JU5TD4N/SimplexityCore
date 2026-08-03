using System;
using Object = UnityEngine.Object;

namespace GrumpyCatGames.Simplexity.Common.Extensions
{
	public static class GenericExtensions
	{
		private const string PackageName = "com.grumpy_cat_games.simplexity";

		/// <summary>
		/// Returns the object itself if it exists, null otherwise.
		/// </summary>
		/// <remarks>
		/// This method helps differentiate between a null reference and a destroyed Unity object. Unity's "== null" check
		/// can incorrectly return true for destroyed objects, leading to misleading behaviour. The OrNull method use
		/// Unity's "null check", and if the object has been marked for destruction, it ensures an actual null reference is returned,
		/// aiding in correctly chaining operations and preventing NullReferenceExceptions.
		/// </remarks>
		/// <typeparam name="T">The type of the object.</typeparam>
		/// <param name="obj">The object being checked.</param>
		/// <returns>The object itself if it exists and not destroyed, null otherwise.</returns>
		public static T OrNull<T>(this T obj) where T : Object => obj ? obj : null;

		/// <summary>
		/// Returns whether or not a object is null.
		/// </summary>
		/// <typeparam name="T">The data type.</typeparam>
		/// <param name="obj">The input to parse.</param>
		/// <returns>Returns whether or not the input is null.</returns>
		public static bool IsNull<T>(this T obj) where T : class => obj is null;

		/// <summary>
		/// Returns whether or not a string is null.
		/// </summary>
		/// <param name="str">The string to parse.</param>
		/// <returns>Returns whether or not the string is null.</returns>
		public static bool IsNull(this string str) => string.IsNullOrEmpty(str);

		/// <summary>
		/// Returns whether or not a obj is NOT null.
		/// </summary>
		/// <typeparam name="T">The data type.</typeparam>
		/// <param name="obj">The input to parse.</param>
		/// <returns>Returns whether or not the input is NOT null.</returns>
		public static bool NotNull<T>(this T obj) where T : class => obj is not null;

		/// <summary>
		/// Returns whether or not a string is NOT null.
		/// </summary>
		/// <param name="str">The string to parse.</param>
		/// <returns>Returns whether or not the string is NOT null.</returns>
		public static bool NotNull(this string str) => !string.IsNullOrEmpty(str);

		/// <summary>
		/// Checks if value is 0 using default or double.Epsilon comparison.
		/// </summary>
		/// <typeparam name="T">Suitable value type.</typeparam>
		/// <param name="value">Value to check.</param>
		/// <returns>True if value is zero, False otherwise.</returns>
		public static bool IsZero<T>(this T value) where T : struct, IEquatable<T>
		{
			if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
			{
				return Math.Abs(Convert.ToDouble(value)) < double.Epsilon;
			}

			return value.Equals(default);
		}

		/// <summary>
		/// Checks if value is NOT 0 using default or double.Epsilon comparison.
		/// </summary>
		/// <typeparam name="T">Suitable value type.</typeparam>
		/// <param name="value">Value to check.</param>
		/// <returns>True if value is NOT zero, False otherwise.</returns>
		public static bool NotZero<T>(this T value) where T : struct, IEquatable<T> => !IsZero(value);

		/// <summary>
		/// Returns an empty array.
		/// </summary>
		/// <remarks> 
		/// More performant than just setting array to 0.
		/// </remarks>
		/// <typeparam name="T">Suitable array type.</typeparam>
		/// <param name="array">Array to empty.</param>
		/// <returns>Empty array of same type.</returns>
		public static T[] EmptyArray<T>(this T[] array)
		{
			return Array.Empty<T>();
		}

		/// <summary>
		/// Add DontDestroyOnLoad flag to game object.
		/// </summary>
		/// <remarks>
		/// This method adds '[DD]' to the front of the game object's name to help with identification
		/// </remarks>
		/// <param name="obj">The string to parse.</param>
		/// <returns>Returns whether or not the string is null.</returns>
		public static void DontDestroy(this Object target)
		{
			target.name = $"[DD] {target.name}";
			Object.DontDestroyOnLoad(target);
		}
	}
}