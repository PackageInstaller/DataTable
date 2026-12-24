namespace Game.Base.Serialize
{
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class UnionTypeAttribute : Attribute
	{
		public Type UnionType { get; set; }

		public UnionTypeAttribute(Type t)
		{
			((UnionTypeAttribute)(this)).UnionType = (Type)(t);
		}
	}
}
