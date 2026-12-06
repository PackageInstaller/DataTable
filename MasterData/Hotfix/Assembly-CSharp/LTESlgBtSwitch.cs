using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using CommonFrameWork;
using UnityEngine;

public class LTESlgBtSwitch : LevelTriggerEventBase
{
	public string BtAsset;

	private const string MDOGJLFCGDA = "bt_asset_path";

	private const string HOCHIFGEAPF = "monster_group_ids";

	private readonly StringBuilder DCMCGLJBNCN = new StringBuilder();

	private string KKEMMPAEMFC => gameObject.name;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 46.ToString());
		string text = string.Empty;
		if (string.IsNullOrEmpty(BtAsset))
		{
			Debug.LogError(KKEMMPAEMFC + " has error occured, 未配置行为树路径");
		}
		else
		{
			text = "Assets/" + BtAsset;
			text = text.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			BehaviorSourceAsset bPNAMLNEDMJ;
			if (text.Length > 7 && (object)(bPNAMLNEDMJ = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<BehaviorSourceAsset>(text)) != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(bPNAMLNEDMJ);
			}
			else
			{
				Debug.LogError(KKEMMPAEMFC + " has error occured, 找不到对应的行为树资源：" + text);
			}
		}
		DCMCGLJBNCN.Clear();
		DCMCGLJBNCN.Append(text);
		DCMCGLJBNCN.Append('|');
		List<int> list = PDDEOKECIMH();
		if (list.Count > 0)
		{
			foreach (int item in list)
			{
				int value = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + item;
				DCMCGLJBNCN.Append(value);
				DCMCGLJBNCN.Append(',');
			}
			DCMCGLJBNCN.Remove(DCMCGLJBNCN.Length - 1, 1);
		}
		else
		{
			Debug.LogError(KKEMMPAEMFC + " has error occured, 怪物组未配置");
		}
		JJFCCPGGFEN.SetAttribute("args", DCMCGLJBNCN.ToString());
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		BtAsset = JJFCCPGGFEN.GetAttribute("bt_asset_path");
		string attribute = JJFCCPGGFEN.GetAttribute("monster_group_ids");
		if (!string.IsNullOrEmpty(attribute))
		{
			string[] array = attribute.Split(',');
			if (roleObjs.Length != array.Length)
			{
				roleObjs = new GameObject[array.Length];
			}
			if (array.Length != 0)
			{
				numOfRole = array.Length;
				for (int i = 0; i < array.Length; i++)
				{
					int dONIJOKCEHD = int.Parse(array[i]);
					roleObjs[i] = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, dONIJOKCEHD);
				}
			}
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 54.ToString());
		PLDPOFHAAMB.SetAttribute("bt_asset_path", BtAsset);
		List<int> list = PDDEOKECIMH();
		if (list.Count > 0)
		{
			DCMCGLJBNCN.Clear();
			foreach (int item in list)
			{
				DCMCGLJBNCN.Append(item);
				DCMCGLJBNCN.Append(',');
			}
			DCMCGLJBNCN.Remove(DCMCGLJBNCN.Length - 1, 1);
			PLDPOFHAAMB.SetAttribute("monster_group_ids", DCMCGLJBNCN.ToString());
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
