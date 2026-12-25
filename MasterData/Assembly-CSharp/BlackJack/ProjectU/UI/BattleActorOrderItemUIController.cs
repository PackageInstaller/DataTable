using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleActorOrderItemUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_root;

	[AutoBind("./SerialNumberText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_serialNumberText;

	[AutoBind("./DamageBG", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_damageRateRoot;

	[AutoBind("./DamageBG/Num", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_damageRateText;

	[AutoBind("./HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headGroup;

	public BattleActorItemUIController BattleActionOrderUICtrl { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		BattleActionOrderUICtrl = GameObjectUtility.AddControllerToGameObject<BattleActorItemUIController>(m_headGroup);
	}

	public void Initialize(int p1)
	{
		BattleActionOrderUICtrl.Initialize(p1);
		if (m_serialNumberText != null)
		{
			ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(p1 + 1);
			if (configDataNumberInfo != null)
			{
				m_serialNumberText.text = configDataNumberInfo.Complex;
			}
		}
	}

	public void UpdateView(int p1)
	{
		m_root.SetActiveSafely(BattleActionOrderUICtrl.UpdateView(p1));
		m_damageRateRoot.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu);
	}

	public void SetDamageRate(float p1)
	{
		m_damageRateText.SetTextSafely(p1.ToString("F1"));
	}

	public void Hide()
	{
		m_root.SetActiveSafely(p2: false);
		BattleActionOrderUICtrl.Hide();
	}
}
