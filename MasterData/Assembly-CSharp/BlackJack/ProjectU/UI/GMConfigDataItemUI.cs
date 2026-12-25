using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMConfigDataItemUI : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./text0", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_indexText;

	[AutoBind("./text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_configNametext;

	[AutoBind("./text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_allLoadedConfigNumText;

	[AutoBind("./text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_usedConfigNumText;

	[AutoBind("./text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_loadedAssetNumText;

	[AutoBind("./text5", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_allAssetNumText;

	[AutoBind("./text6", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalConfigNumText;

	public void SetItemData(ConfigDataLoadInfo p1)
	{
		if (p1 == null)
		{
			this.SetActiveSafely(p2: false);
			return;
		}
		this.SetActiveSafely(p2: true);
		m_image.SetAlpha((m_itemIndex % 2 == 0) ? 0.5f : 0.25f);
		m_indexText.text = m_itemIndex.ToString();
		m_configNametext.text = p1.ConfigName;
		m_allLoadedConfigNumText.text = p1.AllLoadedConfigNum.ToString();
		m_usedConfigNumText.text = p1.UsedConfigNum.ToString();
		m_loadedAssetNumText.text = p1.LoadedAssetNum.ToString();
		m_allAssetNumText.text = p1.AllAssetNum.ToString();
		m_totalConfigNumText.text = p1.AllConfigNum.ToString();
	}
}
