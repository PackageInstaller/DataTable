using System;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.MLActivity;

public class MLMovePathSetting : MonoBehaviour
{
	[Tooltip("角色ShowID")]
	public int CharacterShowID;

	[Tooltip("默认停留动作")]
	public string DefStayAnimation;

	[Tooltip("默认随机穿插动作")]
	public string DefStayRandAnimation;

	[Tooltip("移动动作")]
	public string MoveAnimation;

	[Tooltip("移动速度")]
	public float MoveSpeed;

	public Transform MoveNode;

	[HideInInspector]
	public int CurNodeIdx = -1;

	[HideInInspector]
	public int DestNodeIdx = -1;

	[HideInInspector]
	public float mCurStayTime;

	[HideInInspector]
	public MLMovePathNode[] Nodes;

	[HideInInspector]
	private MultiplexLinearActivityMapTask mTask;

	public MLMoveCharacter mMoveCharacter;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public Transform MoveTrans => MoveNode;

	private void Start()
	{
		Nodes = GetComponentsInChildren<MLMovePathNode>();
	}

	public void Initial(MultiplexLinearActivityMapTask p1)
	{
		if (mMoveCharacter != null)
		{
			p1.NewCharacterManager.RemoveActor(mMoveCharacter.mChrShowID);
			mMoveCharacter.Destroy();
		}
		else
		{
			mMoveCharacter = new MLMoveCharacter();
		}
		mTask = p1;
		mMoveCharacter.SetParent(MoveNode);
		mMoveCharacter.CreateCharacterByShowID(CharacterShowID);
		p1.NewCharacterManager.AddActor(CharacterShowID, mMoveCharacter.ChrObj);
		for (int i = 0; i < Nodes.Length; i++)
		{
			Nodes[i].Cfg = p1.mCfgs.get_Item(i);
		}
		int num = -1;
		for (int j = 0; j < Nodes.Length && Nodes[j].Cfg != null && Nodes[j].IsComplete(); j++)
		{
			num++;
		}
		StayOnNode(num);
		mTask.mCameraCtrl.SetMaxRightMargin(Nodes[CurNodeIdx].transform.position.x);
		mTask.mFinishAllNode = num == Nodes.Length - 1;
	}

	public void UnInitialize()
	{
		if (mMoveCharacter != null)
		{
			mTask.NewCharacterManager.AddActor(CharacterShowID, mMoveCharacter.ChrObj);
			mMoveCharacter.Destroy();
		}
	}

	public void OnClickNode(MLMovePathNode p1)
	{
		if (IsMoving())
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < Nodes.Length; i++)
		{
			if (Nodes[i] == p1)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			MoveTo(num);
		}
	}

	public void StayOnNode(int p1, bool p2 = false)
	{
		CurNodeIdx = Mathf.Clamp(p1, 0, Nodes.Length - 1);
		mCurStayTime = 0f;
		string maintainAnimation = DefStayAnimation;
		mMoveCharacter.AniPlayer.RandomAnimation.Clear();
		MLMovePathNode mLMovePathNode = Nodes[CurNodeIdx];
		MoveTrans.position = mLMovePathNode.transform.position;
		MoveTrans.rotation = mLMovePathNode.transform.rotation;
		if (!string.IsNullOrEmpty(mLMovePathNode.StayAnimation))
		{
			maintainAnimation = mLMovePathNode.StayAnimation;
		}
		if (!string.IsNullOrEmpty(mLMovePathNode.RandAnimation))
		{
			mMoveCharacter.AniPlayer.RandomAnimation.Add(mLMovePathNode.RandAnimation);
		}
		mMoveCharacter.AniPlayer.MaintainAnimation = maintainAnimation;
		mMoveCharacter.AniPlayer._0024rob();
		if (p2)
		{
			mTask.mSceneActionPlayer.PlayActionList(mLMovePathNode.Cfg.UnLockBeforeAction.ToList(), () =>
			{
				ShowLevelDesUI(CurNodeIdx);
			});
		}
	}

	public bool MoveTo(int p1)
	{
		int p2 = 0;
		if (p1 <= CurNodeIdx)
		{
			if (CurNodeIdx == p1)
			{
				if (Nodes[CurNodeIdx].IsComplete())
				{
					ShowLevelDesUI(CurNodeIdx);
				}
				else if (Nodes[CurNodeIdx].IsUnlock(ref p2))
				{
					StayOnNode(CurNodeIdx, p2: true);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
				}
			}
			else
			{
				ShowLevelDesUI(p1);
			}
			return false;
		}
		if (!Nodes[p1].IsUnlock(ref p2))
		{
			if (p2 == 7310)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024XZD(mTask.mSetting.ActivityID);
				if (iLBOperationalActivityBase != null)
				{
					DateTime currServerTime = PlayerContext.GetCurrServerTime();
					DateTime dateTime = iLBOperationalActivityBase._0024Gke();
					if (Nodes[p1].Cfg.DaysSinceFuncOpen > 0)
					{
						DateTime dateTime2 = dateTime.AddDays(Nodes[p1].Cfg.DaysSinceFuncOpen);
						if (currServerTime.Date < dateTime2.Date)
						{
							int days = (dateTime2.Date - currServerTime.Date).Days;
							if (days > 0)
							{
								TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), days));
								return false;
							}
						}
					}
				}
			}
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return false;
		}
		DestNodeIdx = p1;
		mMoveCharacter.AniPlayer.RandomAnimation.Clear();
		mMoveCharacter.AniPlayer.MaintainAnimation = MoveAnimation;
		mMoveCharacter.AniPlayer._0024rob();
		return true;
	}

	public bool IsMoving()
	{
		if (DestNodeIdx >= 0 && DestNodeIdx < Nodes.Length && DestNodeIdx != CurNodeIdx)
		{
			return true;
		}
		return false;
	}

	public void UpdateMove(float p1)
	{
		if (DestNodeIdx < 0 || DestNodeIdx >= Nodes.Length || DestNodeIdx == CurNodeIdx)
		{
			return;
		}
		_ = Nodes[CurNodeIdx];
		MLMovePathNode mLMovePathNode = null;
		int curNodeIdx = CurNodeIdx;
		curNodeIdx = ((DestNodeIdx <= CurNodeIdx) ? (curNodeIdx - 1) : (curNodeIdx + 1));
		mLMovePathNode = Nodes[curNodeIdx];
		if (mLMovePathNode == null)
		{
			return;
		}
		Vector3 vector = mLMovePathNode.transform.position - MoveTrans.position;
		float num = p1 * MoveSpeed;
		if (vector.sqrMagnitude < num * num)
		{
			CurNodeIdx = curNodeIdx;
			if (CurNodeIdx == DestNodeIdx)
			{
				StayOnNode(CurNodeIdx, p2: true);
				mTask.FollowMoveCharacter(p1: false);
			}
			else
			{
				MoveTrans.position = Vector3.MoveTowards(MoveTrans.position, mLMovePathNode.transform.position, num);
				mTask.FocusToMoveCharacter(p1: false);
			}
		}
		else
		{
			MoveTrans.transform.rotation = Quaternion.LookRotation(vector.normalized);
			MoveTrans.position = Vector3.MoveTowards(MoveTrans.position, mLMovePathNode.transform.position, num);
			mTask.FocusToMoveCharacter(p1: false);
		}
	}

	public void ShowLevelDesUI(int p1)
	{
		if (p1 >= 0 && p1 < Nodes.Length)
		{
			MLMovePathNode mLMovePathNode = Nodes[p1];
			mTask.mUITask.m_ctrl.Show(mLMovePathNode.Cfg);
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (Nodes != null)
		{
			Gizmos.color = Color.yellow;
			for (int i = 0; i < Nodes.Length - 1; i++)
			{
				Gizmos.DrawLine(Nodes[i].transform.position, Nodes[i + 1].transform.position);
			}
		}
	}

	private void Update()
	{
		if (mMoveCharacter != null)
		{
			UpdateMove(Time.smoothDeltaTime);
			mMoveCharacter.Update(Time.smoothDeltaTime);
		}
	}
}
