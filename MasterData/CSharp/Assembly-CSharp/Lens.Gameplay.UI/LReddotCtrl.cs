using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class LReddotCtrl : MonoBehaviour
{
	private Animation _anim;

	public static string[] animNames = new string[3] { "anim_reddot_new_{0}", "anim_reddot_normal_{0}", "anim_reddot_small_{0}" };

	private bool _state;

	public bool State => _state;

	public event Action<bool> StateChanged;

	private void Awake()
	{
		_anim = GetComponent<Animation>();
	}

	public void SetState(bool state)
	{
		if (_state == state)
		{
			if (state && !gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			else if (!state && gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
			}
			return;
		}
		_state = state;
		if (state)
		{
			gameObject.SetActive(value: true);
			PlayAnim("show");
		}
		else
		{
			HideNow();
		}
		StateChanged?.Invoke(_state);
	}

	private void OnEnable()
	{
		if (_state)
		{
			PlayAnim("show");
		}
		else
		{
			PlayAnim("hide");
		}
	}

	private void HideNow()
	{
		if (!PlayAnim("fade") && !PlayAnim("hide"))
		{
			gameObject.SetActive(value: false);
		}
	}

	private bool PlayAnim(string key)
	{
		if (_anim == null)
		{
			return false;
		}
		bool result = false;
		string[] array = animNames;
		for (int i = 0; i < array.Length; i++)
		{
			string animation = string.Format(array[i], key);
			if ((bool)_anim.GetClip(animation))
			{
				_anim.Play(animation);
				result = true;
			}
		}
		return result;
	}
}
