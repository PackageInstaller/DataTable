using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class BattleEnterGameNotifyItemView : UIListTemplateBase
{
	private enum EItemState
	{
		None,
		Opening,
		Staying,
		Closing,
		Closed
	}

	[SerializeField]
	public ComUserEntryItemView EntryItem;

	[SerializeField]
	public UITextMeshPro txtPlayerName;

	[SerializeField]
	public UITextMeshPro txtJoinGame;

	[SerializeField]
	public new Animation Anim;

	[SerializeField]
	public float StayTime = 5f;

	public UILayoutGroup UILayoutGroup;

	private float mEnterStateTime = -1f;

	private float mTotalTime = -1f;

	private EItemState mState;

	private const string mAnimName_Open = "";

	private const string mAnimName_Staying = "";

	private const string mAnimName_Closing = "";

	public void Open(World _world, int _titleId, string _playerName)
	{
		EntryItem.InGameRefresh(_titleId);
		txtPlayerName.text = _playerName;
		EntryItem.ChangeHeadState(showHide: false);
		ChangeState(_world, EItemState.Opening);
		CalcText();
		UILayoutGroup.RefreshLayout();
	}

	public void CalcText()
	{
		float x = txtJoinGame.GetPreferredValues().x;
		RectTransform component = txtJoinGame.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(x, component.sizeDelta.y);
		RectTransform component2 = txtPlayerName.GetComponent<RectTransform>();
		float x2 = txtPlayerName.GetPreferredValues().x;
		int num = 429;
		component2.sizeDelta = ((x + x2 > (float)num) ? new Vector2((float)num - x, component2.sizeDelta.y) : new Vector2(x2, component2.sizeDelta.y));
	}

	public void Recycle(World _world)
	{
		if (Anim != null && Anim.isPlaying)
		{
			Anim.Stop();
		}
		ChangeState(_world, EItemState.None);
	}

	public bool CanRecycle()
	{
		return mState == EItemState.Closed;
	}

	private void ChangeState(World _world, EItemState _state)
	{
		mState = _state;
		mEnterStateTime = _world.CommandFrameTime;
		PlayAnim();
	}

	private void PlayAnim()
	{
		string text = string.Empty;
		switch (mState)
		{
		case EItemState.Opening:
			text = "";
			break;
		case EItemState.Staying:
			text = "";
			break;
		case EItemState.Closing:
			text = "";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (Anim.isPlaying)
			{
				Anim.Stop();
			}
			AnimationClip clip = Anim.GetClip(text);
			mTotalTime = clip.length;
			Anim.Play(text);
		}
		else if (mState == EItemState.Staying)
		{
			mTotalTime = StayTime;
		}
		else if (mState == EItemState.Opening || mState == EItemState.Closing)
		{
			mTotalTime = 0f;
		}
		else
		{
			mTotalTime = -1f;
		}
	}

	public void OnUpdate(World _world)
	{
		if (!(mTotalTime < 0f) && !(_world.CommandFrameTime - mEnterStateTime < mTotalTime))
		{
			switch (mState)
			{
			case EItemState.Opening:
				ChangeState(_world, EItemState.Staying);
				UILayoutGroup.RefreshLayout();
				break;
			case EItemState.Closing:
				ChangeState(_world, EItemState.Closed);
				break;
			case EItemState.Staying:
				ChangeState(_world, EItemState.Closing);
				break;
			}
		}
	}
}
