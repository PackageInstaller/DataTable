using System;
using GameLogic.Helper;
using UnityEngine;

public class DEffect_Toggle : MonoBehaviour
{
	private static readonly string TOGGLE_EFFECT = "UICommon_Toggle";

	public GameObject slider;

	public GameObject[] swithes;

	public UIWidget[] selects;

	public UIWidget[] unselects;

	public UILayoutTable uiLayout;

	private Animation[] _anims;

	private int _index;

	public int Index => _index;

	private void Awake()
	{
		_index = 0;
		Init();
	}

	public void SwitchTo(int index, Action finish = null, bool noSlideAnim = false)
	{
		if (index < 0 || swithes == null || index >= swithes.Length)
		{
			return;
		}
		if (uiLayout != null)
		{
			uiLayout.Reposition();
			if (_index == index)
			{
				if (selects != null && index < selects.Length)
				{
					GLMisc.SetActive(selects[index], in_enable: true);
				}
				if (unselects != null && index < unselects.Length)
				{
					GLMisc.SetActive(unselects[index], in_enable: false);
				}
				finish?.Invoke();
				return;
			}
			if (selects != null && _index < selects.Length)
			{
				GLMisc.SetActive(selects[_index], in_enable: false);
			}
			if (unselects != null && _index < unselects.Length)
			{
				GLMisc.SetActive(unselects[_index], in_enable: true);
			}
			if (selects != null && index < selects.Length)
			{
				GLMisc.SetActive(selects[index], in_enable: true);
			}
			if (unselects != null && index < unselects.Length)
			{
				GLMisc.SetActive(unselects[index], in_enable: false);
			}
			finish?.Invoke();
			_index = index;
			return;
		}
		if (_index == index)
		{
			if (selects != null && index < selects.Length)
			{
				selects[index].alpha = 1f;
			}
			if (unselects != null && index < unselects.Length)
			{
				unselects[index].alpha = 0f;
			}
			finish?.Invoke();
			return;
		}
		if (selects != null && _index < selects.Length)
		{
			selects[_index].alpha = 0f;
		}
		if (unselects != null && _index < unselects.Length)
		{
			unselects[_index].alpha = 1f;
		}
		if (_anims != null && _index < _anims.Length && _anims[_index] != null)
		{
			_anims[_index].Stop();
		}
		if (slider != null)
		{
			if (noSlideAnim)
			{
				Vector3 localPosition = slider.transform.parent.InverseTransformPoint(swithes[index].transform.position);
				slider.transform.localPosition = localPosition;
				if (index < _anims.Length && _anims != null && index < _anims.Length && _anims[index] != null)
				{
					_anims[index].Play(TOGGLE_EFFECT);
				}
				finish?.Invoke();
			}
			else
			{
				TweenPosition.Begin(slider, 0.15f, slider.transform.parent.InverseTransformPoint(swithes[index].transform.position)).SetOnFinished(() =>
				{
					if (index < _anims.Length && _anims != null && index < _anims.Length && _anims[index] != null)
					{
						_anims[index].Play(TOGGLE_EFFECT);
					}
					finish?.Invoke();
				});
			}
		}
		else
		{
			if (index < _anims.Length && _anims != null && index < _anims.Length && _anims[index] != null)
			{
				_anims[index].Play(TOGGLE_EFFECT);
			}
			finish?.Invoke();
		}
		_index = index;
	}

	public void ResetSliderPos()
	{
		if (uiLayout != null)
		{
			uiLayout.Reposition();
		}
		if (!(slider != null) || swithes == null)
		{
			return;
		}
		if (swithes.Length != 0)
		{
			if (_index < swithes.Length && swithes[_index] != null)
			{
				slider.transform.position = swithes[_index].transform.position;
			}
			GLMisc.SetActive(slider.gameObject, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(slider.gameObject, in_enable: false);
		}
	}

	private void Init()
	{
		if (swithes != null && swithes.Length != 0)
		{
			_anims = new Animation[swithes.Length];
			for (int i = 0; i < swithes.Length; i++)
			{
				if (swithes[i] != null)
				{
					_anims[i] = swithes[i].SafeAddComponent<Animation>();
					AnimationClip animationClip = GLMisc.LoadUIAnimation(TOGGLE_EFFECT);
					if (animationClip != null)
					{
						_anims[i].AddClip(animationClip, TOGGLE_EFFECT);
					}
				}
			}
		}
		if (slider != null && swithes != null)
		{
			if (swithes.Length != 0)
			{
				if (_index < swithes.Length && swithes[_index] != null)
				{
					slider.transform.position = swithes[_index].transform.position;
				}
				GLMisc.SetActive(slider.gameObject, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(slider.gameObject, in_enable: false);
			}
		}
		if (selects != null)
		{
			for (int j = 0; j < selects.Length; j++)
			{
				if (!(selects[j] == null))
				{
					if (uiLayout != null)
					{
						GLMisc.SetActive(selects[j], j == _index);
					}
					else
					{
						selects[j].alpha = ((j == _index) ? 1 : 0);
					}
				}
			}
		}
		if (unselects == null)
		{
			return;
		}
		for (int k = 0; k < unselects.Length; k++)
		{
			if (!(unselects[k] == null))
			{
				if (uiLayout != null)
				{
					GLMisc.SetActive(unselects[k], k != _index);
				}
				else
				{
					unselects[k].alpha = ((k != _index) ? 1 : 0);
				}
			}
		}
	}

	public void SetRedPoint(int index, bool show, int x = 0, int y = 0)
	{
		if (selects != null && index < selects.Length)
		{
			GLMisc.SetRedPoint(selects[index].transform, show, x, y);
		}
		if (unselects != null && index < unselects.Length)
		{
			GLMisc.SetRedPoint(unselects[index].transform, show, x, y);
		}
	}

	public void SetNewRedPoint(int index, bool show, int x = 0, int y = 0)
	{
		if (selects != null && index < selects.Length)
		{
			GLMisc.SetNewRedPoint(selects[index].transform, show, x, y);
		}
		if (unselects != null && index < unselects.Length)
		{
			GLMisc.SetNewRedPoint(unselects[index].transform, show, x, y);
		}
	}
}
