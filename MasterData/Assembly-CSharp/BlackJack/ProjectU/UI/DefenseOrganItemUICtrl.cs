using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DefenseOrganItemUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_itemState;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImg;

	[AutoBind("./RankGroup/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValue;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_costValue;

	[AutoBind("./CountValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countValue;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetInfo(int _1, int _1, int _1, string _1 = null)
	{
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1);
		if (configDataSelfBuildSectOrganInfo == null)
		{
			Debug.LogError("organCfg == null:" + _1);
			return;
		}
		Sprite sprite = AssetUtility.GetSprite(configDataSelfBuildSectOrganInfo.Icon);
		m_headImg.SetSpriteSafely(sprite);
		if (m_costValue != null)
		{
			m_costValue.SetTextSafely(configDataSelfBuildSectOrganInfo.Cost);
		}
		m_levelValue.SetTextSafely(_1);
		m_countValue.SetTextSafely(_1);
		if (m_itemState != null)
		{
			m_itemState.SetToUIStateExtra((!string.IsNullOrEmpty(_1)) ? _1 : "Normal");
		}
	}
}
