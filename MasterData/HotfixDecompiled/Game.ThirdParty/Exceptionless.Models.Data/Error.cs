namespace Exceptionless.Models.Data
{
	public class Error : InnerError
	{
		public static class KnownDataKeys
		{
			public const string ExtraProperties = "@ext";

			public const string TargetInfo = "@target";
		}

		public ModuleCollection Modules { get; set; }

		public Error()
		{
			Modules = new ModuleCollection();
		}

		protected bool Equals(Error other)
		{
			if (Equals((InnerError)other))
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
			return Equals((Error)obj);
		}

		public override int GetHashCode()
		{
			return (base.GetHashCode() * 397) ^ ((Modules != null) ? Modules.GetCollectionHashCode() : 0);
		}
	}
}
