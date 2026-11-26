using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class FormationCommandBlock : MonoBehaviour, IBlock
{
	public LImage img;

	public Sprite fight;

	public Sprite follow;

	public Sprite defence;

	public HoverComponent FightCommand;

	public HoverComponent FollowCommand;

	public HoverComponent DefenceCommand;

	public LButton FightButton;

	public LButton FollowButton;

	public LButton DefenceButton;

	private EFormationBattleStateType currentCommand;

	private LButton selectedCommandButton;

	private Color grey = new Color(0.7f, 0.7f, 0.7f, 1f);

	public LButton warPathButton;

	public UIEffectControl loopEffect;

	public UIEffectControl startEffect;

	private bool m_isWarPathReady;

	void IBlock.Initialize()
	{
		warPathButton.gameObject.SetActive(value: false);
	}

	public void OnStart()
	{
		warPathButton.onClick.RemoveAllListeners();
		warPathButton.onClick.AddListener(() =>
		{
		});
		m_isWarPathReady = false;
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
		warPathButton.gameObject.SetActive(value: false);
	}

	void IBlock.Dispose()
	{
	}

	private void ResetUI()
	{
	}

	private void TryEnterState(LButton button, EFormationBattleStateType state)
	{
	}
}
