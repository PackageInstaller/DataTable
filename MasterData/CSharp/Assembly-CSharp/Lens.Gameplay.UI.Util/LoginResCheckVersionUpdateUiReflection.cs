using System;
using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.UI.Util;

internal static class LoginResCheckVersionUpdateUiReflection
{
	private const string TypeFullName = "Lens.Gameplay.Managers.VersionUpdateUI";

	private const string AssemblyShortName = "AzurLoader";

	private static Type s_type;

	private static PropertyInfo s_currentGetter;

	private static MethodInfo s_begin;

	private static MethodInfo s_apply;

	private static MethodInfo s_end;

	private static FieldInfo s_fieldAppVersion;

	private static FieldInfo s_fieldAssetVersion;

	private static bool s_resolveFailed;

	private static bool EnsureResolved()
	{
		if (s_resolveFailed)
		{
			return false;
		}
		if (s_type != null)
		{
			return true;
		}
		s_type = Type.GetType("Lens.Gameplay.Managers.VersionUpdateUI, AzurLoader", throwOnError: false, ignoreCase: false);
		if (s_type == null)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				if (string.Equals(assembly.GetName().Name, "AzurLoader", StringComparison.Ordinal))
				{
					s_type = assembly.GetType("Lens.Gameplay.Managers.VersionUpdateUI");
					if (s_type != null)
					{
						break;
					}
				}
			}
		}
		if (s_type == null)
		{
			s_resolveFailed = true;
			return false;
		}
		s_currentGetter = s_type.GetProperty("Current", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
		s_begin = s_type.GetMethod("BeginResourceVerifyProgressUI", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(string) }, null);
		s_apply = s_type.GetMethod("ApplyResourceVerifyProgressUI", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(float) }, null);
		s_end = s_type.GetMethod("EndResourceVerifyProgressUI", BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
		s_fieldAppVersion = s_type.GetField("AppVersion", BindingFlags.Instance | BindingFlags.Public);
		s_fieldAssetVersion = s_type.GetField("AssetVersion", BindingFlags.Instance | BindingFlags.Public);
		if (s_currentGetter == null || s_begin == null || s_apply == null || s_end == null)
		{
			s_type = null;
			s_resolveFailed = true;
			return false;
		}
		return true;
	}

	public static Component GetCurrentInstance()
	{
		if (!EnsureResolved())
		{
			return null;
		}
		return s_currentGetter.GetValue(null) as Component;
	}

	public static Component GetComponentInChildren(GameObject root)
	{
		if (root == null || !EnsureResolved())
		{
			return null;
		}
		return root.GetComponentInChildren(s_type, includeInactive: true);
	}

	public static void SetAppAndAssetVersion(Component instance, string appVersion, string assetVersion)
	{
		if (!(instance == null) && EnsureResolved())
		{
			s_fieldAppVersion?.SetValue(instance, appVersion);
			s_fieldAssetVersion?.SetValue(instance, assetVersion);
		}
	}

	public static void BeginResourceVerifyProgressUI(Component instance, string statusMessage)
	{
		if (!(instance == null) && EnsureResolved())
		{
			s_begin.Invoke(instance, new object[1] { statusMessage });
		}
	}

	public static void ApplyResourceVerifyProgressUI(Component instance, float progress01)
	{
		if (!(instance == null) && EnsureResolved())
		{
			s_apply.Invoke(instance, new object[1] { progress01 });
		}
	}

	public static void EndResourceVerifyProgressUI(Component instance)
	{
		if (!(instance == null) && EnsureResolved())
		{
			s_end.Invoke(instance, null);
		}
	}
}
