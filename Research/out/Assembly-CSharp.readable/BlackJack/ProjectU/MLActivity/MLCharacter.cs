using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.MLActivity;

public class MLCharacter
{
	public AnimationPlayer AniPlayer = new AnimationPlayer();

	public int mChrShowID;

	public Transform m_chrParent;

	public CharacterBoneBinder m_boneBinder;

	public NormalSceneActor ChrObj;

	public virtual GameObject GetShowCharObj
	{
		get
		{
			if (ChrObj == null)
			{
				return null;
			}
			return ChrObj.gameObject;
		}
	}

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void SetParent(Transform p1)
	{
		m_chrParent = p1;
	}

	public bool CreateCharacterByShowID(int p1)
	{
		if (ChrObj != null)
		{
			if (mChrShowID == p1)
			{
				return true;
			}
			Destroy();
		}
		mChrShowID = p1;
		if (mChrShowID <= 0)
		{
			return false;
		}
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(0, mChrShowID, m_chrParent.transform);
		ChrObj = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		ChrObj.Initialize(mChrShowID, 0);
		transform.localPosition = Vector3.zero;
		Initial();
		return ChrObj != null;
	}

	protected virtual void Initial()
	{
		if (ChrObj != null)
		{
			m_boneBinder = ChrObj.GetComponent<CharacterBoneBinder>();
			ChrObj.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
		}
		AniPlayer.PlayAnimator = GetAnimator();
	}

	public void DestroyChrObj()
	{
		if (ChrObj != null)
		{
			ChrObj.UnInitialize();
			SceneActorUtility.DespawnTransform(ChrObj.transform);
		}
		ChrObj = null;
	}

	public virtual void Destroy()
	{
		DestroyChrObj();
	}

	protected virtual Animator GetAnimator()
	{
		if (ChrObj == null)
		{
			return null;
		}
		return ChrObj.GetComponent<Animator>();
	}

	public virtual void OnInteraction()
	{
		Debug.Log("OnClick:" + m_chrParent.name);
	}

	public virtual void OnCurShowHudChange()
	{
	}

	public virtual void OnCurShowHudSet()
	{
	}

	public virtual void Show(bool p1)
	{
		if (ChrObj != null)
		{
			bool activeSelf = ChrObj.gameObject.activeSelf;
			ChrObj.SetActiveSafely(p1);
			_ = (activeSelf != p1) & p1;
		}
	}

	public void Update(float p1)
	{
		AniPlayer._0024Qob(p1);
	}

	protected virtual bool OnOperationSelectedEnd(int p1)
	{
		return true;
	}

	protected void OnOperationEnd(int p1)
	{
	}
}
