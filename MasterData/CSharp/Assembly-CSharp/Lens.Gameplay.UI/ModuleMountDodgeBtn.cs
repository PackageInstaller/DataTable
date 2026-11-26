using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMountDodgeBtn : UIModule
{
	protected class Const
	{
		public static string txt_skillCd = "txt_skillCd";

		public static string fill_maskSkill = "fill_maskSkill";

		public static string go_skillCd = "go_skillCd";
	}

	private const string TXT_SKILL_CD = "txt_skillCd";

	private const string FILL_MASK_SKILL = "fill_maskSkill";

	private const string GO_SKILL_CD = "go_skillCd";

	private const string ACTIVE_CD = "active_cd";

	private const string CD_FILL_AMOUNT = "cdFillAmount";

	private const string GO_SKILL_READY = "go_skillReady";

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillCd;

	private LImageBinderWrapFloat m_fillMaskSkill;

	private GameObjectBinderWrapBool m_goSkillCd;

	private GameObjectBinderWrapBool m_activeCd;

	private LImageBinderWrapFloat m_cdFillAmount;

	private GameObjectBinderWrapBool m_goSkillReady;

	private TimerComponent _timer;

	private bool _isPC;

	private readonly float _minZRotationCd = -85.5f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtSkillCd = new LTextMeshProUGUIBinderWrap<string>("txt_skillCd", bind);
		m_fillMaskSkill = new LImageBinderWrapFloat("fill_maskSkill", bind);
		m_goSkillCd = new GameObjectBinderWrapBool("go_skillCd", bind);
		m_activeCd = new GameObjectBinderWrapBool("active_cd", bind);
		m_cdFillAmount = new LImageBinderWrapFloat("cdFillAmount", bind);
		m_goSkillReady = new GameObjectBinderWrapBool("go_skillReady", bind);
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		_isPC = AppConfigManager.IsPcPlatformForUI;
		_timer.AddTimer("ModuleMountDodgeBtn", SetTime);
	}

	private void SetTime(float deltaTime)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity?.GetEntity<MountEntity>() == null)
		{
			return;
		}
		CoolDown coolDown = controllingEntity?.GetEntity<MountEntity>().data.dodgeCoolDown;
		if (!coolDown.Ready())
		{
			bind.SetBool(Const.go_skillCd, val: true);
			float num = MyFloatUtility.GetFloat(coolDown.coolTime);
			float num2 = MyFloatUtility.GetFloat(coolDown.coolDown);
			if (_isPC)
			{
				bind.SetFloat(Const.fill_maskSkill, num / num2);
			}
			else
			{
				m_activeCd.Value = true;
				m_cdFillAmount.Value = Mathf.Lerp(0.26f, 0.74f, num / num2);
				m_goSkillReady.Value = false;
			}
			bind.SetString(Const.txt_skillCd, (math.round(num * 10f) * 0.1f).ToString());
		}
		else
		{
			bind.SetBool(Const.go_skillCd, val: false);
			if (!_isPC)
			{
				m_activeCd.Value = false;
				m_goSkillReady.Value = true;
			}
		}
	}

	public override void OnClose()
	{
		_timer.RemoveTimer("ModuleMountDodgeBtn");
	}
}
