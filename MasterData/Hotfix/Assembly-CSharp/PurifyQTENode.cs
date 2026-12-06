using GameLogic.Helper;
using UnityEngine;
using UnityEngine.UI;

public class PurifyQTENode : QTENodeBase
{
	[Header("动效")]
	public Animator animCtrl_QTE;

	[Header("进度环")]
	public Image uiImage_scroll;

	[Header("按住特效")]
	public GameObject effObj_drag;

	[Header("四周特效")]
	public GameObject effObj_around;

	[Header("净化特效")]
	public GameObject effObj_clear;

	private bool _pressQTE;

	private float _allTime = 3f;

	private float _nowTime;

	private bool _end;

	private void Update()
	{
		if (_pressQTE)
		{
			_nowTime += Time.deltaTime;
			if (_nowTime > _allTime + 0.1f)
			{
				_pressQTE = false;
				_nowTime = 0f;
				_end = true;
				SetEndAnim();
			}
		}
		else
		{
			if (_nowTime == 0f)
			{
				return;
			}
			_nowTime -= Time.deltaTime * 3f;
			if (_nowTime < 0f)
			{
				_nowTime = 0f;
			}
		}
		uiImage_scroll.fillAmount = _nowTime / _allTime;
	}

	public override void InitParam(int posX, int posY)
	{
		_end = false;
		base.InitParam(posX, posY);
		animCtrl_QTE.Play("UI_QTE_Appear", 0);
	}

	public void Anim_AppearEnd()
	{
		animCtrl_QTE.Play("UI_QTE_Prompt", 0);
	}

	public void Anim_PressEnd()
	{
		animCtrl_QTE.Play("UI_QTE_Press_Circulate", 0);
	}

	public void Anim_DisAppearEnd()
	{
		GLMisc.SetActive(effObj_drag, in_enable: false);
		GLMisc.SetActive(effObj_around, in_enable: true);
		GLMisc.SetActive(effObj_clear, in_enable: true);
	}

	private void Disappear()
	{
		GLMisc.SetActive(effObj_drag, in_enable: false);
		GLMisc.SetActive(effObj_around, in_enable: false);
		GLMisc.SetActive(effObj_clear, in_enable: false);
		Exit();
	}

	public void CB_LongPress()
	{
		if (!_end)
		{
			GLMisc.SetActive(effObj_drag, in_enable: true);
			GLMisc.SetActive(effObj_around, in_enable: true);
			_pressQTE = true;
			animCtrl_QTE.Play("UI_QTE_Press", 0);
		}
	}

	public void CB_RelaxPress()
	{
		if (!_end)
		{
			_pressQTE = false;
			animCtrl_QTE.Play("UI_QTE_Prompt", 0);
			GLMisc.SetActive(effObj_around, in_enable: false);
			GLMisc.SetActive(effObj_drag, in_enable: false);
		}
	}

	private void SetEndAnim()
	{
		GLMisc.SetActive(effObj_clear, in_enable: true);
		animCtrl_QTE.Play("UI_QTE_Disappear", 0);
		Invoke("Anim_DisAppearEnd", 0.1f);
		Invoke("Disappear", 1.5f);
	}
}
