namespace Exceptionless
{
	internal static class ReflectionExtensions
	{
		public static AssemblyName GetAssemblyName(this Assembly assembly)
		{
			try
			{
				return assembly.GetName();
			}
			catch
			{
			}
			return new AssemblyName(assembly.FullName);
		}

		public static DateTime? GetCreationTime(this Assembly assembly)
		{
			try
			{
				return File.GetCreationTimeUtc(assembly.Location);
			}
			catch
			{
			}
			return null;
		}

		public static DateTime? GetLastWriteTime(this Assembly assembly)
		{
			try
			{
				return File.GetLastWriteTimeUtc(assembly.Location);
			}
			catch
			{
			}
			return null;
		}

		public static string GetVersion(this Assembly assembly)
		{
			if (assembly.GetCustomAttribute(typeof(AssemblyVersionAttribute)) is AssemblyVersionAttribute assemblyVersionAttribute)
			{
				return assemblyVersionAttribute.Version;
			}
			return assembly.GetAssemblyName().Version.ToString();
		}

		public static string GetFileVersion(this Assembly assembly)
		{
			if (!(assembly.GetCustomAttribute(typeof(AssemblyFileVersionAttribute)) is AssemblyFileVersionAttribute assemblyFileVersionAttribute))
			{
				return null;
			}
			return assemblyFileVersionAttribute.Version;
		}

		public static string GetInformationalVersion(this Assembly assembly)
		{
			if (!(assembly.GetCustomAttribute(typeof(AssemblyInformationalVersionAttribute)) is AssemblyInformationalVersionAttribute assemblyInformationalVersionAttribute))
			{
				return null;
			}
			return assemblyInformationalVersionAttribute.InformationalVersion;
		}

		public static string GetCompany(this Assembly assembly)
		{
			if (!(assembly.GetCustomAttribute(typeof(AssemblyCompanyAttribute)) is AssemblyCompanyAttribute assemblyCompanyAttribute))
			{
				return null;
			}
			return assemblyCompanyAttribute.Company;
		}
	}
}
