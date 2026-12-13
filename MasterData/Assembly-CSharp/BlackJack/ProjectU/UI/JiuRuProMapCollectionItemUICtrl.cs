using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProMapCollectionItemUICtrl : UIControllerBase
{
	[AutoBind("./MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mapNameText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateMapItem(string _1, string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			m_mapImage.sprite = AssetUtility.GetSprite(_1);
		}
		m_mapNameText.SetTextSafely(_1);
	}
}
