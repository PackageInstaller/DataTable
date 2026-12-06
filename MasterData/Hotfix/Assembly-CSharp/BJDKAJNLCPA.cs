using System.Runtime.CompilerServices;
using LogEngine;

public class BJDKAJNLCPA
{
	[CompilerGenerated]
	private EPKCLGJDHJM MKJEEILFABN__BackingField;

	private const string IOMEDJJFACK = ".asset";

	private const string BIKNABMIGBC = ".prefab";

	public EPKCLGJDHJM JCKANLNOLGO
	{
		[CompilerGenerated]
		get
		{
			return MKJEEILFABN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKJEEILFABN__BackingField = value;
		}
	}

	public string AMONFLDBEAO(uint MFEDIPDEJIO)
	{
		string text = JCKANLNOLGO.FPGEFLMBLHH;
		string text2 = MPNJKIGHNKL();
		if (!string.IsNullOrEmpty(text2))
		{
			return "Assets/ConfigPrefab/Character/DarKov/" + text2 + "/" + text + "/ai_behaviour_forbid_config.asset";
		}
		return string.Empty;
	}

	private string IHOPFHFDILB(uint MFEDIPDEJIO)
	{
		if (JCKANLNOLGO.LEPFNOBMMAA.Length >= MFEDIPDEJIO && MFEDIPDEJIO != 0)
		{
			return JCKANLNOLGO.FPGEFLMBLHH + JCKANLNOLGO.LEPFNOBMMAA.get_Chars((int)(MFEDIPDEJIO - 1));
		}
		return JCKANLNOLGO.FPGEFLMBLHH;
	}

	public string CCBCFGLBPBG(uint MFEDIPDEJIO)
	{
		string text = JCKANLNOLGO.FPGEFLMBLHH;
		string text2 = MPNJKIGHNKL();
		if (!string.IsNullOrEmpty(text2))
		{
			return "Assets/ConfigPrefab/Character/DarKov/" + text2 + "/" + text + "/animancer_config.asset";
		}
		return string.Empty;
	}

	private string MPNJKIGHNKL()
	{
		switch ((DNMFNOMJCFL)JCKANLNOLGO.HGNEHDNOFMH)
		{
		case DNMFNOMJCFL.PlayerAssets:
			return "Player";
		case DNMFNOMJCFL.EnemyAssets:
			return "Enemy";
		case DNMFNOMJCFL.NpcAssets:
			return "NPC";
		default:
			LoggerHelper.Error($"[ModelRes] 未处理的模型类型 TypeCode={JCKANLNOLGO.HGNEHDNOFMH} model={JCKANLNOLGO.FPGEFLMBLHH}, 资源路径为空,角色视图不会加载");
			return string.Empty;
		}
	}

	public BJDKAJNLCPA(long BADPKMFGDFF)
	{
		JCKANLNOLGO = LKPKEOCIFAI.JFAIMDEOJDG.GetDataById(BADPKMFGDFF);
	}

	public string CLGLCIFGEKK(uint MFEDIPDEJIO)
	{
		string text = JCKANLNOLGO.FPGEFLMBLHH;
		string text2 = IHOPFHFDILB(MFEDIPDEJIO);
		string text3 = MPNJKIGHNKL();
		if (!string.IsNullOrEmpty(text3))
		{
			return "Assets/ConfigPrefab/Character/DarKov/" + text3 + "/" + text + "/FPS_" + text2 + ".prefab";
		}
		return string.Empty;
	}

	public string NPIDCMONCCH(uint MFEDIPDEJIO)
	{
		string text = JCKANLNOLGO.FPGEFLMBLHH;
		string text2 = MPNJKIGHNKL();
		if (!string.IsNullOrEmpty(text2))
		{
			return "Assets/ConfigPrefab/Character/DarKov/" + text2 + "/" + text + "/animancer_layer_config.asset";
		}
		return string.Empty;
	}
}
