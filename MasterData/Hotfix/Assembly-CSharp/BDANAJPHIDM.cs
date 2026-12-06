using UnityEngine;
using UnityEngine.Playables;

public class BDANAJPHIDM : PlayableBehaviour
{
	public string HMJBFGGCMLI = "";

	public bool LMPIFLMPPFN;

	private GameObject MPKNKOHEBDC;

	public override void PrepareFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (MPKNKOHEBDC == null)
		{
			Debug.LogError("场景路径物体未找到，或Active==false");
		}
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (LMPIFLMPPFN)
		{
			PGGIPMNNIKI();
		}
		else
		{
			ENGADFKMDHK();
		}
	}

	public override void OnGraphStart(Playable GJIMKFDJNAL)
	{
	}

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
	}

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (LMPIFLMPPFN)
		{
			ENGADFKMDHK();
		}
		else
		{
			PGGIPMNNIKI();
		}
	}

	public void PGGIPMNNIKI()
	{
		if (MPKNKOHEBDC == null)
		{
			MPKNKOHEBDC = GameObject.Find(HMJBFGGCMLI);
		}
		if ((bool)MPKNKOHEBDC)
		{
			MPKNKOHEBDC.SetActive(value: true);
		}
	}

	public void ENGADFKMDHK()
	{
		if (MPKNKOHEBDC == null)
		{
			MPKNKOHEBDC = GameObject.Find(HMJBFGGCMLI);
		}
		if ((bool)MPKNKOHEBDC)
		{
			MPKNKOHEBDC.SetActive(value: false);
		}
	}
}
