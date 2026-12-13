using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFormationRiftBufUICtrl : UIControllerBase
{
	public static string Res = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/InBattleDescriptionPanel.prefab";

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DetailPanel/Desc", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc;

	[AutoBind("./DetailPanel/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	public void UpdateView(int _1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo != null)
		{
			m_nameText.text = configDataActorBufInfo.NameDesc;
			m_desc.text = configDataActorBufInfo.BuffDesc;
		}
	}
}
