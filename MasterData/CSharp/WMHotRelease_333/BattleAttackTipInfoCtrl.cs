using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleAttackTipInfoCtrl : HotBehaviour
{
	public Image HPBar;

	public Image ArmorBar;

	public Image RealHPBar;

	public Image RealArmorBar;

	public Text Name;

	public Text HPNum;

	public Text ArmorNum;

	public CanvasGroup CanvasGroup;

	private Vector3 _animStartPos = Vector3.zero;

	private float _tempEnd;

	public static BattleAttackTipInfoCtrl GetBattleAttackTip(GameObject parent, UnitForces type)
	{
		return LogicUtils.AddGameObjectChild(path: (!UnitForcesManager.Inst.IsPlayerFriend(type)) ? "ScenePrefabs/Battle/BattleUI/BattleUnitAttackInfoEnemy" : "ScenePrefabs/Battle/BattleUI/BattleUnitAttackInfo", parent: parent.transform, siblingIndex: -1, goName: string.Empty).GetHotComponent<BattleAttackTipInfoCtrl>().InitOnLoad(type);
	}

	private BattleAttackTipInfoCtrl InitOnLoad(UnitForces type)
	{
		if (UnitForcesManager.Inst.IsPlayerFriend(type))
		{
			_animStartPos = new Vector3(-200f, 0f, 0f);
			_tempEnd = 10f;
		}
		else
		{
			_animStartPos = new Vector3(200f, 0f, 0f);
			_tempEnd = -10f;
		}
		transform.localPosition = _animStartPos;
		return this;
	}

	public void ShowEnterAnim()
	{
		Sequence s = DOTween.Sequence();
		s.Append(transform.DOLocalMoveX(_tempEnd, 0.4f));
		s.Append(transform.DOLocalMoveX(0f, 0.1f));
		CanvasGroup.DOFade(1f, 0.5f);
	}

	public void Hide()
	{
		transform.localPosition = _animStartPos;
		CanvasGroup.alpha = 0f;
	}
}
