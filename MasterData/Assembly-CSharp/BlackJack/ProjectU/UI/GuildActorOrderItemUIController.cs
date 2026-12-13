using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildActorOrderItemUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_root;

	[AutoBind("./SerialNumberText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_serialNumberText;

	[AutoBind("./HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headGroup;

	public GuildActorItemUIController BattleActionOrderUICtrl { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		BattleActionOrderUICtrl = GameObjectUtility.AddControllerToGameObject<GuildActorItemUIController>(m_headGroup);
	}

	public void Initialize(int _1)
	{
		BattleActionOrderUICtrl.Initialize(_1);
		if (m_serialNumberText != null)
		{
			ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(_1 + 1);
			if (configDataNumberInfo != null)
			{
				m_serialNumberText.text = configDataNumberInfo.Complex;
			}
		}
	}

	public void UpdateView(int _1)
	{
		m_root.SetActiveSafely(BattleActionOrderUICtrl.UpdateView(_1));
	}

	public void Hide()
	{
		m_root.SetActiveSafely(_1: false);
		BattleActionOrderUICtrl.Hide();
	}
}
