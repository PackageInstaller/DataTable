using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Playables;

namespace GF.DarKov.ECS;

public abstract class DarKovPlayableAssetBase<TTask> : DarKovPlayableAssetBase where TTask : GKAIIDMNPMN, new()
{
	public override DarKovPlayableAssetExportData BICILOIBHDL()
	{
		DarKovPlayableAssetExportData darKovPlayableAssetExportData = base.BICILOIBHDL();
		darKovPlayableAssetExportData.TaskType = typeof(TTask).AssemblyQualifiedName;
		return darKovPlayableAssetExportData;
	}
}
public abstract class DarKovPlayableAssetBase : PlayableAsset, global::ALBHEBFHEEB<DarKovPlayableAssetExportData>, DCKGKJHHGPA
{
	public EOOBCALLNAF UpdateType;

	[HideInInspector]
	public float StartTime;

	[HideInInspector]
	public float Duration;

	[HideInInspector]
	public float UpdateInterval;

	public abstract string ClipName { get; }

	[Obsolete("CreateAssetFromExportData() 仅用于迁移/编辑器用途。运行时请改用 DarKovSkillTimelineExportUtility.ValidateAndMigrate(...) + CreateTaskFromExportData()。")]
	public static DarKovPlayableAssetBase BENFLFOKPEF(DarKovPlayableAssetExportData DOMLBIENDCL)
	{
		DOMLBIENDCL = KEJMNNMOGLO.IGKGCKBGDDN(DOMLBIENDCL);
		if (DOMLBIENDCL == null)
		{
			return null;
		}
		Type type = COEIFLMGJOH(DOMLBIENDCL.AssetType);
		if (type == null || type.IsAbstract || !typeof(DarKovPlayableAssetBase).IsAssignableFrom(type))
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovSkill] 无法根据导出数据创建 Clip，AssetType={0}", DOMLBIENDCL.AssetType);
			return null;
		}
		DarKovPlayableAssetBase darKovPlayableAssetBase = ScriptableObject.CreateInstance(type) as DarKovPlayableAssetBase;
		if (darKovPlayableAssetBase == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovSkill] Clip 资产实例化失败，AssetType={0}", DOMLBIENDCL.AssetType);
			return null;
		}
		if (!string.IsNullOrWhiteSpace(DOMLBIENDCL.AssetJson))
		{
			JsonUtility.FromJsonOverwrite(DOMLBIENDCL.AssetJson, darKovPlayableAssetBase);
		}
		darKovPlayableAssetBase.StartTime = DOMLBIENDCL.StartTime;
		darKovPlayableAssetBase.Duration = DOMLBIENDCL.Duration;
		darKovPlayableAssetBase.UpdateInterval = DOMLBIENDCL.UpdateInterval;
		return darKovPlayableAssetBase;
	}

	public static GKAIIDMNPMN GGFDHAODLFJ(DarKovPlayableAssetExportData DOMLBIENDCL)
	{
		DOMLBIENDCL = KEJMNNMOGLO.IGKGCKBGDDN(DOMLBIENDCL);
		if (DOMLBIENDCL == null)
		{
			return null;
		}
		GKAIIDMNPMN gKAIIDMNPMN = LPFONOGKCAG(DOMLBIENDCL.TaskType);
		if (gKAIIDMNPMN == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovSkill] 无法根据导出数据创建 Task，TaskType={0}, AssetType={1}", DOMLBIENDCL.TaskType, DOMLBIENDCL.AssetType);
			return null;
		}
		gKAIIDMNPMN.FMAEDOJIBLA = DOMLBIENDCL.ClipId;
		AKJPFKIFANC(DOMLBIENDCL.Parameter, gKAIIDMNPMN);
		gKAIIDMNPMN.ONBGLMOHIKF(DOMLBIENDCL);
		return gKAIIDMNPMN;
	}

	public virtual DarKovPlayableAssetExportData BICILOIBHDL()
	{
		return new DarKovPlayableAssetExportData
		{
			ClipName = ClipName,
			AssetType = GetType().AssemblyQualifiedName,
			TaskType = GOJHDMMCOAL(GetType())?.AssemblyQualifiedName,
			AssetJson = LEPOHMGJBKL(),
			StartTime = StartTime,
			Duration = Duration,
			UpdateType = UpdateType,
			Parameter = NDOOMPLEEBK()
		};
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		_ = 3;
		/*Error near IL_0001: stloc 3 (out-of-bounds)*/;
		if ((int)/*Error near IL_0005: Stack underflow*/ > 48)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	private static Type COEIFLMGJOH(string PDPOGDBLEFK)
	{
		if (string.IsNullOrWhiteSpace(PDPOGDBLEFK))
		{
			return null;
		}
		Type type = Type.GetType(PDPOGDBLEFK);
		if (type != null)
		{
			return type;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			type = assemblies[i].GetType(PDPOGDBLEFK);
			if (type != null)
			{
				return type;
			}
		}
		return null;
	}

	private static Type GOJHDMMCOAL(Type LMBHOHNMDID)
	{
		while (LMBHOHNMDID != null && LMBHOHNMDID != typeof(object))
		{
			if (LMBHOHNMDID.IsGenericType && LMBHOHNMDID.GetGenericTypeDefinition() == typeof(DarKovPlayableAssetBase<>))
			{
				return LMBHOHNMDID.GetGenericArguments()[0];
			}
			LMBHOHNMDID = LMBHOHNMDID.BaseType;
		}
		return null;
	}

	protected DarKovPlayableAssetBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public virtual string LEPOHMGJBKL(bool IFFPFECOJEP = false)
	{
		return JsonUtility.ToJson(this, IFFPFECOJEP);
	}

	public abstract string NDOOMPLEEBK();

	private static void AKJPFKIFANC(string OHONBAIHFMB, GKAIIDMNPMN CALAGKJPPDG)
	{
		CALAGKJPPDG?.KAHDGHAEOPC(OHONBAIHFMB);
	}

	public string LIIFHNDIJAB(bool IFFPFECOJEP = true)
	{
		return JsonUtility.ToJson(BICILOIBHDL(), IFFPFECOJEP);
	}

	public static string ONHDCDFANLH(string PDPOGDBLEFK)
	{
		Type type = COEIFLMGJOH(PDPOGDBLEFK);
		if (!(type != null))
		{
			return null;
		}
		return GOJHDMMCOAL(type)?.AssemblyQualifiedName;
	}

	private static GKAIIDMNPMN LPFONOGKCAG(string GIDBNECCLLE)
	{
		if (string.IsNullOrWhiteSpace(GIDBNECCLLE))
		{
			return null;
		}
		int num = GIDBNECCLLE.IndexOf(',');
		if (num >= 0)
		{
			GIDBNECCLLE = GIDBNECCLLE.Substring(0, num);
		}
		int num2 = GIDBNECCLLE.LastIndexOf('.');
		if (num2 >= 0)
		{
			GIDBNECCLLE = GIDBNECCLLE.Substring(num2 + 1);
		}
		return GIDBNECCLLE switch
		{
			"DarKovSkillAreaTask" => (GKAIIDMNPMN)new DarKovSkillAreaTask(), 
			"DarKovSkillGridTask" => new DarKovSkillGridTask(), 
			"DarKovSkillEffectTask" => new DarKovSkillEffectTask(), 
			"DarKovSkillSummonTask" => new DarKovSkillSummonTask(), 
			"DarKovSkillResultTask" => new DarKovSkillResultTask(), 
			"DarKovSkillTimelineLengthTask" => new DarKovSkillTimelineLengthTask(), 
			"DarKovSkillEntityAniTask" => new DarKovSkillEntityAniTask(), 
			"DarKovSkillWindUpTask" => new DarKovSkillWindUpTask(), 
			"DarKovSkillWindDownTask" => new DarKovSkillWindDownTask(), 
			"DarKovSkillSwitchSkillTask" => new DarKovSkillSwitchSkillTask(), 
			"DarKovSkillAudioTask" => new DarKovSkillAudioTask(), 
			"DarKovSkillMoveTask" => new DarKovSkillMoveTask(), 
			"DarKovSkillWarningTask" => new DarKovSkillWarningTask(), 
			_ => null, 
		};
	}
}
