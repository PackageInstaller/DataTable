using DG.Tweening;
using GameLogic.Helper;
using UnityEngine;

public class DEffect_DungeonResult : MonoBehaviour
{
	[Header("内容模块")]
	public UIWidget uiWidget_content;

	[Header("背景图片元素")]
	public UI2DSprite uiSprite_bg;

	[Header("背景Finish元素")]
	public UI2DSprite uiSprite_finish;

	[Header("背景作战结束元素")]
	public GameObject uiObj_fightOver;

	[Header("背景装饰元素")]
	public GameObject[] arrObj_tips;

	private void Awake()
	{
		uiWidget_content.alpha = 0f;
		uiSprite_bg.transform.localPosition = new Vector3(-1000f, -92f, 0f);
		uiSprite_bg.height = 120;
		uiSprite_finish.transform.localPosition = new Vector3(-10f, -80f, 0f);
		uiSprite_finish.alpha = 0f;
		uiSprite_finish.depth = 3;
		GLMisc.SetActive(uiObj_fightOver, in_enable: false);
		GLMisc.SetActive(arrObj_tips, in_enable: false);
	}

	private void OnEnable()
	{
		AnimFunc1();
	}

	private void AnimFunc1()
	{
		DOTween.To(() => uiSprite_bg.height, (int a) =>
		{
			uiSprite_bg.height = a;
		}, 400, 0.3f);
		DOTween.To(() => uiSprite_bg.transform.localPosition, (Vector3 a) =>
		{
			uiSprite_bg.transform.localPosition = a;
		}, new Vector3(0f, -92f, 0f), 0.3f).OnComplete(AnimFunc2);
	}

	private void AnimFunc2()
	{
		DOTween.To(() => uiSprite_finish.alpha, (float a) =>
		{
			uiSprite_finish.alpha = a;
		}, 1f, 0.2f).OnComplete(AnimFunc3);
	}

	private void AnimFunc3()
	{
		GLMisc.SetActive(uiSprite_finish, in_enable: false);
		DOTween.To(() => uiSprite_bg.height, (int a) =>
		{
			uiSprite_bg.height = a;
		}, 1550, 0.3f).OnComplete(AnimFunc4);
	}

	private void AnimFunc4()
	{
		uiSprite_finish.transform.localPosition = new Vector3(-10f, 660f, 0f);
		uiSprite_finish.depth = 0;
		GLMisc.SetActive(uiSprite_finish, in_enable: true);
		GLMisc.SetActive(uiObj_fightOver, in_enable: true);
		GLMisc.SetActive(arrObj_tips, in_enable: true);
		DOTween.To(() => uiWidget_content.alpha, (float a) =>
		{
			uiWidget_content.alpha = a;
		}, 1f, 0.3f);
	}
}
