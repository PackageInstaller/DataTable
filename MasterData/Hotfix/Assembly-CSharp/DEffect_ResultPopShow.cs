using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameLogic.Helper;
using UnityEngine;

public class DEffect_ResultPopShow : MonoBehaviour
{
	private float bgPosY;

	[Header("隐藏模块")]
	public UIWidget[] arrWidget_models;

	[Header("动效节奏1")]
	public UI2DSprite uiSprite_baseBg;

	[Header("动效节奏2")]
	public UI2DSprite uiSprite_success;

	[Header("动效节奏3")]
	public UIWidget uiWidget_appear;

	[Header("动效节奏4")]
	public UILabel[] arrLabel_beforeTitle;

	public UILabel[] arrLabel_beforeData;

	public UI2DSprite[] arrSprite_arrow;

	public UILabel[] arrLabel_afterData;

	[Header("跳动数字动效")]
	public UILabel[] arrLabel_jump;

	[Header("点击区域节点")]
	public GameObject uiObj_collider;

	private int _limitNum = 1;

	private void Awake()
	{
		bgPosY = uiSprite_baseBg.transform.localPosition.y;
		for (int i = 0; i < arrWidget_models.Length; i++)
		{
			arrWidget_models[i].alpha = 0f;
		}
	}

	private void OnEnable()
	{
		_limitNum--;
		if (_limitNum >= 0)
		{
			if (uiObj_collider != null)
			{
				GLMisc.SetActive(uiObj_collider, in_enable: false);
			}
			Invoke("DoTween1", 0.5f);
		}
	}

	private void DoTween1()
	{
		int recordHeight = uiSprite_baseBg.height;
		arrWidget_models[0].alpha = 1f;
		uiSprite_baseBg.height = 100;
		uiSprite_baseBg.transform.localPosition = new Vector3(-1000f, bgPosY, 0f);
		DOTween.To(() => uiSprite_baseBg.transform.localPosition, (Vector3 a) =>
		{
			uiSprite_baseBg.transform.localPosition = a;
		}, new Vector3(0f, bgPosY, 0f), 0.1f).OnComplete(() =>
		{
			DOTween.To(() => uiSprite_baseBg.height, (int a) =>
			{
				uiSprite_baseBg.height = a;
			}, recordHeight, 0.1f).OnComplete(DoTween2);
		});
	}

	private void DoTween2()
	{
		int height = uiSprite_success.height;
		arrWidget_models[1].alpha = 1f;
		uiSprite_success.height = 0;
		uiSprite_success.alpha = 0f;
		TweenerCore<int, int, NoOptions> t = DOTween.To(() => uiSprite_success.height, (int a) =>
		{
			uiSprite_success.height = a;
		}, height, 0.2f);
		DOTween.To(() => uiSprite_success.alpha, (float a) =>
		{
			uiSprite_success.alpha = a;
		}, 1f, 0.2f);
		t.OnComplete(DoTween3);
	}

	private void DoTween3()
	{
		for (int i = 2; i < arrWidget_models.Length; i++)
		{
			arrWidget_models[i].alpha = 1f;
		}
		for (int j = 0; j < arrLabel_beforeTitle.Length; j++)
		{
			arrLabel_beforeTitle[j].alpha = 0f;
			arrLabel_beforeData[j].alpha = 0f;
			arrSprite_arrow[j].alpha = 0f;
			arrLabel_afterData[j].alpha = 0f;
		}
		DoTween3LabelAppear();
	}

	private void DoTween3LabelAppear()
	{
		for (int i = 0; i < arrLabel_beforeTitle.Length; i++)
		{
			int i2 = i;
			DOTween.To(() => arrLabel_beforeTitle[i2].alpha, (float a) =>
			{
				arrLabel_beforeTitle[i2].alpha = a;
			}, 1f, 0.25f).OnComplete(() =>
			{
				DOTween.To(() => arrLabel_beforeData[i2].alpha, (float a) =>
				{
					arrLabel_beforeData[i2].alpha = a;
				}, 1f, 0.25f).OnComplete(() =>
				{
					DOTween.To(() => arrSprite_arrow[i2].alpha, (float a) =>
					{
						arrSprite_arrow[i2].alpha = a;
					}, 1f, 0.25f).OnComplete(() =>
					{
						DOTween.To(() => arrLabel_afterData[i2].alpha, (float a) =>
						{
							arrLabel_afterData[i2].alpha = a;
						}, 1f, 0.25f).OnComplete(() =>
						{
							if (arrLabel_jump[i2].color != CommonColor.C_151416)
							{
								StartCoroutine("DoJump", arrLabel_jump[i2]);
							}
							if (uiObj_collider != null && !uiObj_collider.activeSelf)
							{
								GLMisc.SetActive(uiObj_collider, in_enable: true);
							}
						});
					});
				});
			});
		}
	}

	private IEnumerator DoJump(UILabel jumpLabel)
	{
		int.TryParse(jumpLabel.text, out var result);
		if (result == 0)
		{
			StopCoroutine(DoJump(jumpLabel));
			yield break;
		}
		int startNum = result - 50;
		for (int i = 0; i < 50; i++)
		{
			jumpLabel.text = (startNum + i + 1).ToString();
			yield return new WaitForEndOfFrame();
		}
		StopCoroutine(DoJump(jumpLabel));
	}
}
