using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Gameplay.UI.Page.Gacha;

public class ModuleGachaGMInfoPrinter : UIModule
{
	private enum EGachaGMRspType
	{
		None,
		GachaLog,
		GachaPoolProb
	}

	private const string TEXT_BLOCK = "text_block";

	private const string SCROLL_OBJ = "scroll_obj";

	private const string PROB_TEXT_BLOCK = "prob_text_block";

	private const string PROB_TEXT_OBJ = "prob_text_obj";

	private LTextMeshProUGUIBinderWrap<string> m_txtBlock;

	private GameObjectBinderWrapBool m_scrollObj;

	private LTextMeshProUGUIBinderWrap<string> m_probTxtBlock;

	private GameObjectBinderWrapBool m_probTxtObj;

	private static readonly Dictionary<EGachaGMRspType, string> m_mapGM2Keywords = new Dictionary<EGachaGMRspType, string>
	{
		[EGachaGMRspType.GachaLog] = "GachaLog",
		[EGachaGMRspType.GachaPoolProb] = "GachaPoolProb"
	};

	private int m_gachaCount;

	private StringBuilder m_lastGachaResult = new StringBuilder();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtBlock = new LTextMeshProUGUIBinderWrap<string>("text_block", bind);
		m_scrollObj = new GameObjectBinderWrapBool("scroll_obj", bind);
		m_probTxtBlock = new LTextMeshProUGUIBinderWrap<string>("prob_text_block", bind);
		m_probTxtObj = new GameObjectBinderWrapBool("prob_text_obj", bind);
	}

	public override void Created()
	{
		NetManager.AddListener<GMCommandSync>(CSProtoIDType.CSProtoGMCommandsSync, OnGachaGMRsp);
	}

	public override void Destroy()
	{
		if (m_scrollObj.Value)
		{
			NetManager.RemoveListener<SCDoGachaRsp>(CSProtoIDType.CSProtoGachaDraw, OnReceiveGacha);
		}
		NetManager.RemoveListener<GMCommandSync>(CSProtoIDType.CSProtoGMCommandsSync, OnGachaGMRsp);
		base.Destroy();
	}

	public void OnGachaGMRsp(int errCode, GMCommandSync rspData)
	{
		if (errCode != 0)
		{
			return;
		}
		string text = Encoding.UTF8.GetString(rspData.result);
		EGachaGMRspType eGachaGMRspType = EGachaGMRspType.None;
		foreach (KeyValuePair<EGachaGMRspType, string> mapGM2Keyword in m_mapGM2Keywords)
		{
			if (text.Contains(mapGM2Keyword.Value))
			{
				eGachaGMRspType = mapGM2Keyword.Key;
			}
		}
		switch (eGachaGMRspType)
		{
		case EGachaGMRspType.GachaLog:
			m_probTxtObj.Value = false;
			PrintGachaInfo(text);
			break;
		case EGachaGMRspType.GachaPoolProb:
			m_scrollObj.Value = false;
			m_probTxtObj.Value = true;
			PrintGachaPoolProb(text);
			break;
		}
	}

	public void PrintGachaInfo(string result)
	{
		if (result.Contains("ON"))
		{
			m_scrollObj.Value = true;
			NetManager.AddListener<SCDoGachaRsp>(CSProtoIDType.CSProtoGachaDraw, OnReceiveGacha);
			return;
		}
		m_scrollObj.Value = false;
		m_probTxtObj.Value = false;
		m_gachaCount = 0;
		m_lastGachaResult.Clear();
		NetManager.RemoveListener<SCDoGachaRsp>(CSProtoIDType.CSProtoGachaDraw, OnReceiveGacha);
	}

	public void OnReceiveGacha(int errorCode, SCDoGachaRsp rspData)
	{
		m_gachaCount++;
		if (errorCode != 0)
		{
			return;
		}
		uint poolId = rspData.poolInfo.gachaPool.poolId;
		string value = "";
		foreach (KeyValuePair<int, TDGacha> item in TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance())
		{
			if (item.Value.gachaId == poolId)
			{
				value = item.Value.gachaName.ToString();
			}
		}
		List<GachaResult> gachaResults = rspData.gachaResults;
		m_lastGachaResult.Append("抽取了");
		m_lastGachaResult.Append(gachaResults.Count);
		m_lastGachaResult.Append("次（第");
		m_lastGachaResult.Append(m_gachaCount);
		m_lastGachaResult.Append("次发送抽取协议)\n");
		m_lastGachaResult.Append("卡池id:");
		m_lastGachaResult.Append(poolId);
		m_lastGachaResult.Append(value);
		m_lastGachaResult.Append("\n");
		m_lastGachaResult.Append("抽卡结果：");
		for (int i = 0; i < gachaResults.Count; i++)
		{
			GachaResult gachaResult = gachaResults.get_Item(i);
			RewardItemInfo mainItem = gachaResult.mainItem;
			m_lastGachaResult.Append(GetItemSettings(mainItem));
			m_lastGachaResult.Append("、");
			if (gachaResult.extraItems != null)
			{
				for (int j = 0; j < gachaResult.extraItems.Count; j++)
				{
					m_lastGachaResult.Append(GetItemSettings(gachaResult.extraItems.get_Item(j), "额外道具"));
					m_lastGachaResult.Append("、");
				}
			}
			if (gachaResult.transformItem != null)
			{
				m_lastGachaResult.Append(GetItemSettings(gachaResult.transformItem, "转换道具"));
			}
		}
		m_lastGachaResult.Append(";\n");
		m_txtBlock.Value = m_lastGachaResult.ToString();
	}

	private string GetItemSettings(RewardItemInfo item, string append = "")
	{
		if (item == null)
		{
			return "";
		}
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig((int)item.itemType, (int)item.itemId);
		if (item.itemType == 1)
		{
			return item.itemId + "(" + itemConfig.name + itemConfig.quality + "星角色)";
		}
		if (item.itemType == 9)
		{
			return item.itemId + "(" + itemConfig.name + itemConfig.quality + "星灵子)";
		}
		return item.itemId + "(" + itemConfig.name + append + ")";
	}

	public void PrintGachaPoolProb(string result)
	{
		m_probTxtBlock.Value = result.Substring(result.IndexOf('\n'));
	}
}
