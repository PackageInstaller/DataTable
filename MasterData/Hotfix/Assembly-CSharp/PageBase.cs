using UnityEngine;

public abstract class PageBase : MonoBehaviour
{
	public Animation _anim;

	public virtual bool IsActive()
	{
		return true;
	}

	public virtual void PlayCloseAnim()
	{
	}

	public virtual void PlayOpenAnim()
	{
	}

	public virtual void RefreshData()
	{
	}
}
