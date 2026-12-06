using AVG3D.Common;
using AVG3DSystem;
using LogEngine;

public class AJIKGMOBLJE : MHBKGGJEDMD
{
	private AVG3DCommand_ChangeUIType EMGJFCJKDFE;

	private IIHAPHKNLBJ NEJIDECLNML = IIHAPHKNLBJ.Default;

	private string JMNIBDIGBHJ = "";

	public IIHAPHKNLBJ NHKPCEKHMKG => NEJIDECLNML;

	public string DMODPBBJBGF => JMNIBDIGBHJ;

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}

	public AJIKGMOBLJE(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		LoggerHelper.Info("avg3D AVG3DCommandChangeUIType");
		if (KILDIENPFIK != null)
		{
			EMGJFCJKDFE = KILDIENPFIK as AVG3DCommand_ChangeUIType;
			LoggerHelper.Info("avg3D AVG3DCommandChangeUIType uiType: " + EMGJFCJKDFE.uiType);
			NEJIDECLNML = EMGJFCJKDFE.uiType;
			if (HEKHEAHDAFN.CAEHMHJDEHC.UIType2WindowName.ContainsKey(NEJIDECLNML))
			{
				JMNIBDIGBHJ = HEKHEAHDAFN.CAEHMHJDEHC.UIType2WindowName.get_Item(NEJIDECLNML);
			}
			else
			{
				LoggerHelper.Error($"AVG3D AVG3DCommandChangeUIType wrong uitype: {NEJIDECLNML}");
			}
		}
		else
		{
			LoggerHelper.Error("avg3D AVG3DCommandChangeUIType avg3DCommandBase == null");
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		AVG3DMessageWindowManager.OpenDefaultWindowName = false;
		AVG3DMessageWindowManager.OpenNoTextWindowName = false;
		if ((KABEFJGNOMD.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.BlackScreen || KABEFJGNOMD.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.BlackScreenProgress) && NEJIDECLNML == IIHAPHKNLBJ.NoText)
		{
			IIHAPHKNLBJ iIHAPHKNLBJ = KABEFJGNOMD.IBLHFEPPAHI.MJKHKJNNGPP(KABEFJGNOMD.BAECKMHJHKB.HPLPHLEFEFM.JIHMJKMMILL);
			JMNIBDIGBHJ = KABEFJGNOMD.CAEHMHJDEHC.UIType2WindowName.get_Item((iIHAPHKNLBJ == IIHAPHKNLBJ.NoText) ? IIHAPHKNLBJ.Default : iIHAPHKNLBJ);
			AVG3DMessageWindowManager.OpenNoTextWindowName = true;
		}
		if (JMNIBDIGBHJ != "")
		{
			foreach (JONJOCHIPIC item in KABEFJGNOMD.BAECKMHJHKB.HPLPHLEFEFM.IKCMEIBPFMP)
			{
				item.IDELALHLBFE(KABEFJGNOMD);
			}
			KABEFJGNOMD.MGBOHCMHCOJ.MODMDEEDHKF(JMNIBDIGBHJ, NEJIDECLNML);
		}
		else if (KABEFJGNOMD.MGBOHCMHCOJ.EBHJKJACFCB != null)
		{
			KABEFJGNOMD.MGBOHCMHCOJ.MODMDEEDHKF(KABEFJGNOMD.MGBOHCMHCOJ.EBHJKJACFCB.MOLMKCBPIAH, NEJIDECLNML);
		}
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.BJEOPOLLBIB(this);
	}
}
