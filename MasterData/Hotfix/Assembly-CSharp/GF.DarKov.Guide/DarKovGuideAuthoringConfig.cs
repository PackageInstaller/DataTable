using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov.Guide;

[CreateAssetMenu(menuName = "新暗区/引导/本地引导配置", fileName = "DarKovGuideAuthoring")]
public sealed class DarKovGuideAuthoringConfig : ScriptableObject
{
	[Tooltip("是否让本地配置参与进场自动线(timing=22 的组进局自动受理)。默认关:半成品配置不该在进局时抢在表格引导前面跑起来。关着时仍然可以用编辑器按钮或调试面板手动强起")]
	public bool autoStart;

	[Tooltip("导入来源表格的绝对路径。导出镜像表格时拿它当模板")]
	public string sourceWorkbookPath;

	public List<GuideAuthoringSheet> sheets = new List<GuideAuthoringSheet>();

	public List<GuideAuthoringSheetSchema> schemas = new List<GuideAuthoringSheetSchema>();

	public int importedOtherSheetCount;

	public bool enabled
	{
		get
		{
			return PlayerPrefs.GetInt("DarKovGuideAuthoring.Enabled", 0) == 1;
		}
		set
		{
			PlayerPrefs.SetInt("DarKovGuideAuthoring.Enabled", value ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	public void OBFAONABLCH(string KGAPEANHGBC, List<GuideAuthoringRow> AFNGPMOHCIG)
	{
		for (int i = 0; i < sheets.Count; i++)
		{
			if (sheets.get_Item(i) != null && sheets.get_Item(i).sheetName == KGAPEANHGBC)
			{
				sheets.get_Item(i).rows = AFNGPMOHCIG;
				return;
			}
		}
		sheets.Add(new GuideAuthoringSheet
		{
			sheetName = KGAPEANHGBC,
			rows = AFNGPMOHCIG
		});
	}

	public void OCMPPMMFJNP(List<int> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		List<GuideAuthoringRow> list = LBPOADKAFHA("tutorial_group", LGAKHOFBHKD: false);
		int num = 0;
		while (list != null && num < list.Count)
		{
			if (list.get_Item(num) != null)
			{
				int num2 = list.get_Item(num).OOCOIBFDPPE("id");
				if (num2 != 0 && !PLDNADKNAIA.Contains(num2))
				{
					PLDNADKNAIA.Add(num2);
				}
			}
			num++;
		}
		List<GuideAuthoringRow> list2 = LBPOADKAFHA("tutorial_page", LGAKHOFBHKD: false);
		int num3 = 0;
		while (list2 != null && num3 < list2.Count)
		{
			if (list2.get_Item(num3) != null)
			{
				int num4 = list2.get_Item(num3).OOCOIBFDPPE("group");
				if (num4 != 0 && !PLDNADKNAIA.Contains(num4))
				{
					PLDNADKNAIA.Add(num4);
				}
			}
			num3++;
		}
		PLDNADKNAIA.Sort();
	}

	public GuideAuthoringRow IIOONFHFAMK(int DONIJOKCEHD)
	{
		List<GuideAuthoringRow> list = LBPOADKAFHA("tutorial_group", LGAKHOFBHKD: false);
		int num = 0;
		while (list != null && num < list.Count)
		{
			if (list.get_Item(num) != null && list.get_Item(num).OOCOIBFDPPE("id") == DONIJOKCEHD)
			{
				return list.get_Item(num);
			}
			num++;
		}
		return null;
	}

	public void HGJPBGKCFGC(int DONIJOKCEHD, List<GuideAuthoringRow> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		List<GuideAuthoringRow> list = LBPOADKAFHA("tutorial_page", LGAKHOFBHKD: false);
		int num = 0;
		while (list != null && num < list.Count)
		{
			if (list.get_Item(num) != null && list.get_Item(num).OOCOIBFDPPE("group") == DONIJOKCEHD)
			{
				PLDNADKNAIA.Add(list.get_Item(num));
			}
			num++;
		}
		PLDNADKNAIA.Sort(MJIEOJJCKPB);
	}

	public GuideAuthoringSheetSchema HHIDGMIBNHD(string KGAPEANHGBC)
	{
		for (int i = 0; i < schemas.Count; i++)
		{
			if (schemas.get_Item(i) != null && schemas.get_Item(i).sheetName == KGAPEANHGBC)
			{
				return schemas.get_Item(i);
			}
		}
		return null;
	}

	public int FEJNPHPHAOF(string KGAPEANHGBC)
	{
		return LBPOADKAFHA(KGAPEANHGBC, LGAKHOFBHKD: false)?.Count ?? 0;
	}

	private static int MJIEOJJCKPB(GuideAuthoringRow ACCGGGPIHAM, GuideAuthoringRow FMDHHEJLPML)
	{
		return ACCGGGPIHAM.OOCOIBFDPPE("id").CompareTo(FMDHHEJLPML.OOCOIBFDPPE("id"));
	}

	public List<GuideAuthoringRow> LBPOADKAFHA(string KGAPEANHGBC, bool LGAKHOFBHKD = true)
	{
		for (int i = 0; i < sheets.Count; i++)
		{
			if (sheets.get_Item(i) != null && sheets.get_Item(i).sheetName == KGAPEANHGBC)
			{
				return sheets.get_Item(i).rows;
			}
		}
		if (!LGAKHOFBHKD)
		{
			return null;
		}
		GuideAuthoringSheet guideAuthoringSheet = new GuideAuthoringSheet
		{
			sheetName = KGAPEANHGBC
		};
		sheets.Add(guideAuthoringSheet);
		return guideAuthoringSheet.rows;
	}
}
