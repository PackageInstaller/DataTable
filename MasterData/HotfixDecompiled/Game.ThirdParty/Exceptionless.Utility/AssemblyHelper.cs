namespace Exceptionless.Utility
{
	public class AssemblyHelper
	{
		public static Assembly GetRootAssembly()
		{
			return Assembly.GetEntryAssembly();
		}

		public static string GetAssemblyTitle()
		{
			Assembly rootAssembly = GetRootAssembly();
			if (rootAssembly == null)
			{
				return string.Empty;
			}
			Attribute[] array = rootAssembly.GetCustomAttributes(typeof(AssemblyTitleAttribute)).ToArray();
			if (array.Length == 0)
			{
				return string.Empty;
			}
			return ((AssemblyTitleAttribute)array[0]).Title;
		}

		public static List<Type> GetTypes(IExceptionlessLog log)
		{
			List<Type> list = new List<Type>();
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					if (!assembly.IsDynamic)
					{
						list.AddRange(assembly.GetExportedTypes());
					}
				}
				catch (Exception exception)
				{
					log.Error(typeof(AssemblyHelper), exception, $"An error occurred while getting types for assembly \"{assembly}\".");
				}
			}
			return list;
		}
	}
}
