namespace Exceptionless.Models.Data
{
	public class SimpleError : SimpleInnerError
	{
		public static class KnownDataKeys
		{
			public const string ExtraProperties = "@ext";
		}

		public ModuleCollection Modules { get; set; }

		public SimpleError()
		{
			Modules = new ModuleCollection();
		}

		protected bool Equals(SimpleError other)
		{
			if (Equals((SimpleInnerError)other))
			{
				return Modules.CollectionEquals(other.Modules);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			if (obj.GetType() != GetType())
			{
				return false;
			}
			return Equals((SimpleError)obj);
		}

		public override int GetHashCode()
		{
			return (base.GetHashCode() * 397) ^ ((Modules != null) ? Modules.GetCollectionHashCode() : 0);
		}
	}
}
