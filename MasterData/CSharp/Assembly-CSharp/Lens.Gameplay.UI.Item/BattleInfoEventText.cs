using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.Item;

public class BattleInfoEventText : UIModule
{
	public enum BattleTextInfoType
	{
		Counter,
		Block,
		Pet,
		Parry
	}

	private const string ANIM = "anim";

	private Animation m_anim;

	private static readonly string[] DISMISS_ANIM_NAMES = new string[4] { "anim_battle_measure_counter_hide", "anim_battle_measure_justblock_hide", "anim_battle_measure_kingsattack_hide", "anim_battle_measure_justblock_hide" };

	private static readonly string[] SHOW_ANIM_NAMES = new string[4] { "anim_battle_measure_counter", "anim_battle_measure_justblock", "anim_battle_measure_kingsattack", "anim_battle_measure_justblock" };

	public BattleTextInfoType Type { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
	}

	public override void Created()
	{
	}

	public void SetType(BattleTextInfoType type)
	{
		Type = type;
	}

	public void PlayDismissAnim()
	{
		m_anim.Play(DISMISS_ANIM_NAMES[(int)Type]);
	}

	public void PlayShowAnim()
	{
		m_anim.Play(SHOW_ANIM_NAMES[(int)Type]);
	}

	public bool IsAnimPlaying()
	{
		return m_anim.isPlaying;
	}

	public override void OnClose()
	{
	}
}
