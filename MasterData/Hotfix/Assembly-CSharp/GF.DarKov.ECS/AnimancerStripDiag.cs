using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace GF.DarKov.ECS;

internal static class AnimancerStripDiag
{
	private const string FOILADMOGMP = "[AnimancerStripDiag]";

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Run()
	{
		if (!IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.TPoseProbe))
		{
			return;
		}
		try
		{
			KHENENBLIPI();
			JGKDOGMBDCK();
			APHFJFJHKPI();
		}
		catch (Exception arg)
		{
			Debug.LogWarning(string.Format("{0} 诊断本身抛异常(也是裁切的信号): {1}", "[AnimancerStripDiag]", arg));
		}
	}

	private static void JGKDOGMBDCK()
	{
		string[] array = new string[9] { "Animancer.AnimancerComponent", "Animancer.NamedAnimancerComponent", "Animancer.AnimancerPlayable", "Animancer.AnimancerState", "Animancer.AnimancerLayer", "Animancer.ClipState", "Animancer.MixerState", "Animancer.AnimancerEvent", "Animancer.AnimancerEvent+Sequence" };
		foreach (string text in array)
		{
			Type type = BFPCOEHIMLC(text);
			if (type == null)
			{
				Debug.LogWarning("[AnimancerStripDiag] ❌ 关键类型缺失: " + text);
				continue;
			}
			Debug.LogWarning("[AnimancerStripDiag] ✔ 关键类型存在: " + type.FullName + "  (Assembly=" + type.Assembly.GetName().Name + ")");
		}
	}

	private static Type BFPCOEHIMLC(string JMEANDNHGMI)
	{
		Type type = Type.GetType(JMEANDNHGMI);
		if (type != null)
		{
			return type;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				type = assembly.GetType(JMEANDNHGMI, throwOnError: false);
				if (type != null)
				{
					return type;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private static void APHFJFJHKPI()
	{
		(string, string)[] array = new (string, string)[8]
		{
			("Animancer.AnimancerComponent", "Play"),
			("Animancer.AnimancerComponent", "Playable"),
			("Animancer.AnimancerPlayable", "Play"),
			("Animancer.AnimancerState", "Events"),
			("Animancer.AnimancerState", "NormalizedTime"),
			("Animancer.AnimancerState", "Time"),
			("Animancer.AnimancerState", "Length"),
			("Animancer.AnimancerState", "IsLooping")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			Type type = BFPCOEHIMLC(item);
			if (!(type == null))
			{
				MemberInfo[] member = type.GetMember(item2, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				if (member == null || member.Length == 0)
				{
					Debug.LogWarning("[AnimancerStripDiag] ❌ 关键成员缺失: " + item + "." + item2 + " —— 多半被 ManagedStrippingLevel 裁掉,需要 link.xml 保留");
				}
				else
				{
					Debug.LogWarning(string.Format("{0} ✔ 关键成员存在: {1}.{2} (overloads={3})", "[AnimancerStripDiag]", item, item2, member.Length));
				}
			}
		}
	}

	private static void KHENENBLIPI()
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		Assembly[] array = assemblies.Where((Assembly a) => (a.GetName().Name ?? string.Empty).IndexOf("Animancer", StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
		Debug.LogWarning(string.Format("{0} AppDomain 已加载程序集总数={1}, 其中名字含 'Animancer' 的有 {2} 个", "[AnimancerStripDiag]", assemblies.Length, array.Length));
		if (array.Length == 0)
		{
			Debug.LogWarning("[AnimancerStripDiag] ❌ 未在 AppDomain 找到任何 Animancer 程序集 —— 程序集被完整裁切 / 没被引用 / 未参与编译");
			return;
		}
		Assembly[] array2 = array;
		foreach (Assembly assembly in array2)
		{
			int num2 = -1;
			int num3 = -1;
			string text = "<n/a>";
			try
			{
				text = assembly.Location;
			}
			catch
			{
			}
			try
			{
				num2 = assembly.GetExportedTypes().Length;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[AnimancerStripDiag] " + assembly.GetName().Name + " GetExportedTypes 异常: " + ex.GetType().Name + ": " + ex.Message);
			}
			try
			{
				num3 = assembly.GetTypes().Length;
			}
			catch (ReflectionTypeLoadException ex2)
			{
				num3 = ex2.Types?.Length ?? (-1);
				Debug.LogWarning(string.Format("{0} {1} GetTypes ReflectionTypeLoadException, partialCount={2}", "[AnimancerStripDiag]", assembly.GetName().Name, num3));
			}
			Debug.LogWarning("[AnimancerStripDiag] ✔ Assembly FullName=" + assembly.FullName + "\n          Location=" + text + "\n" + $"          IsDynamic={assembly.IsDynamic} ReflectionOnly={assembly.ReflectionOnly}\n" + $"          ExportedTypes={num2}  AllTypes={num3}");
			try
			{
				Type[] array3 = (from t in assembly.GetTypes()
					where t.Namespace != null && t.Namespace.StartsWith("Animancer", StringComparison.Ordinal)
					select t).ToArray();
				Debug.LogWarning(string.Format("{0}   命名空间 Animancer.* 下类型数={1} (参考:未裁切完整版通常 > 100)", "[AnimancerStripDiag]", array3.Length));
			}
			catch
			{
			}
		}
	}
}
