using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMCompareConfigDataItemUI : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./text0", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_indexText;

	[AutoBind("./text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_configNametext;

	[AutoBind("./text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_oldAllLoadedConfigNumText;

	[AutoBind("./text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_oldUsedConfigNumText;

	[AutoBind("./text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_oldLoadedAssetNumText;

	[AutoBind("./text5", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_oldAllAssetNumText;

	[AutoBind("./text6", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_oldTotalConfigNumText;

	[AutoBind("./text7", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_newAllLoadedConfigNumText;

	[AutoBind("./text8", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_newUsedConfigNumText;

	[AutoBind("./text9", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_newLoadedAssetNumText;

	[AutoBind("./text10", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_newAllAssetNumText;

	[AutoBind("./text11", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_newTotalConfigNumText;

	public void SetItemData(GMCompareConfigInfo _1)
	{
		if (_1 == null)
		{
			this.SetActiveSafely(_1: false);
			return;
		}
		this.SetActiveSafely(_1: true);
		m_image.SetAlpha((m_itemIndex % 2 == 0) ? 0.5f : 0.25f);
		m_indexText.text = m_itemIndex.ToString();
		m_configNametext.text = _1.OldInfo.ConfigName;
		m_oldAllLoadedConfigNumText.text = _1.OldInfo.AllLoadedConfigNum.ToString();
		m_oldUsedConfigNumText.text = _1.OldInfo.UsedConfigNum.ToString();
		m_oldLoadedAssetNumText.text = _1.OldInfo.LoadedAssetNum.ToString();
		m_oldAllAssetNumText.text = _1.OldInfo.AllAssetNum.ToString();
		m_oldTotalConfigNumText.text = _1.OldInfo.AllConfigNum.ToString();
		m_newAllLoadedConfigNumText.text = _1.NewInfo.AllLoadedConfigNum.ToString();
		m_newUsedConfigNumText.text = _1.NewInfo.UsedConfigNum.ToString();
		m_newLoadedAssetNumText.text = _1.NewInfo.LoadedAssetNum.ToString();
		m_newAllAssetNumText.text = _1.NewInfo.AllAssetNum.ToString();
		m_newTotalConfigNumText.text = _1.NewInfo.AllConfigNum.ToString();
		m_newAllLoadedConfigNumText.color = ((_1.OldInfo.AllLoadedConfigNum == _1.NewInfo.AllLoadedConfigNum) ? Color.black : Color.red);
		m_newUsedConfigNumText.color = ((_1.OldInfo.UsedConfigNum == _1.NewInfo.UsedConfigNum) ? Color.black : Color.red);
		m_newLoadedAssetNumText.color = ((_1.OldInfo.LoadedAssetNum == _1.NewInfo.LoadedAssetNum) ? Color.black : Color.red);
		m_newAllAssetNumText.color = ((_1.OldInfo.AllAssetNum == _1.NewInfo.AllAssetNum) ? Color.black : Color.red);
		m_newTotalConfigNumText.color = ((_1.OldInfo.AllConfigNum == _1.NewInfo.AllConfigNum) ? Color.black : Color.red);
	}
}
