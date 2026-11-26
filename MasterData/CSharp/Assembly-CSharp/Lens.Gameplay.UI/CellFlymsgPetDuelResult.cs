using System;
using Azur.Gameplay.Table;
using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.UI.PetDuel;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellFlymsgPetDuelResult : UIModuleAsyncImageBase, IFlymsgListCell<PetDuelResultNotifyData>
{
	private const string TXT_WIN_PET_NAME = "txt_winPetName";

	private const string TXT_LOSE_PET_NAME = "txt_losePetName";

	public Tween moveTween;

	private Color playerColor;

	private Color enemyColor;

	private Animation anim;

	private LTextMeshProUGUI winText;

	private LTextMeshProUGUI loseText;

	private PetDuelResultNotifyData data;

	public Action OnNext { get; set; }

	public Action OnEnd { get; set; }

	public void Show(PetDuelResultNotifyData msg)
	{
		gameObject.SetActive(value: true);
		data = msg;
		SetResultInfo();
		PlayShowAnimation();
	}

	public override void Created()
	{
		ColorUtility.TryParseHtmlString("#7ed6ff", out playerColor);
		ColorUtility.TryParseHtmlString("#ff848a", out enemyColor);
		anim = gameObject.GetComponent<Animation>();
		winText = bind.GetComponent<LTextMeshProUGUI>("txt_winPetName");
		loseText = bind.GetComponent<LTextMeshProUGUI>("txt_losePetName");
	}

	public override void OnClose()
	{
		base.OnClose();
		StopTimer("doNext");
		StopTimer("doHide");
		StopTimer("doDespawn");
		moveTween?.Kill();
		moveTween = null;
		OnNext = null;
		OnEnd = null;
	}

	public override void Destroy()
	{
		moveTween?.Kill();
		moveTween = null;
		base.Destroy();
	}

	private void SetResultInfo()
	{
		if (data != null)
		{
			TDPet tDPet = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.enemy.petConfigId);
			TDPet tDPet2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.player.petConfigId);
			if (data.isWin)
			{
				winText.text = tDPet2.GetName();
				winText.color = playerColor;
				loseText.text = tDPet.GetName();
				loseText.color = enemyColor;
			}
			else
			{
				winText.text = tDPet.GetName();
				winText.color = enemyColor;
				loseText.text = tDPet2.GetName();
				loseText.color = playerColor;
			}
		}
	}

	private void PlayShowAnimation()
	{
		anim.Play(data.isWin ? "anim_petbattle_killtip_B" : "anim_petbattle_killtip_R");
		NewOrResetTimer("doNext", (float f) =>
		{
			OnNext?.Invoke();
		}, 0.1f);
		NewOrResetTimer("doHide", (float f) =>
		{
			anim.Play("anim_petbattle_killtip_out");
		}, 2.5f);
		NewOrResetTimer("doDespawn", (float f) =>
		{
			if (moveTween != null)
			{
				moveTween.Kill();
				moveTween = null;
			}
			OnEnd?.Invoke();
			OnEnd = null;
		}, 2.83f);
	}
}
