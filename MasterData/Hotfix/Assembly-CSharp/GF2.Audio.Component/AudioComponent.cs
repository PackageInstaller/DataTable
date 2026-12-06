using UnityEngine;

namespace GF2.Audio.Component;

public class AudioComponent : MonoBehaviour
{
	public bool IsPreload;

	public bool isLoop;

	public float loopInterval = 1f;

	public bool DebugSwitcherInBattle;

	public PlayOption[] Options;

	private float HPIHJEBNDCC;

	public virtual void NJJLBHEFHAE()
	{
	}

	public virtual void POGLIBIBLFC()
	{
		IsPreload = false;
	}

	public void HLLBIJMPGMI()
	{
		LEFBMCLIMMG();
	}

	protected virtual void EHDBFLGLKEE()
	{
	}

	public virtual CBHBABBBDFO OGDHKENHNEN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void HIEPALDHNLH(HCJBCKHMBFB AEPEFAEPBBL)
	{
	}

	protected virtual void OnDisable()
	{
		OFCHJEBIIKP();
	}

	private void LEFBMCLIMMG()
	{
		if (Options != null)
		{
			for (int i = 0; i < Options.Length; i++)
			{
				Options[i].audioComponentType = OGDHKENHNEN();
			}
		}
	}

	protected virtual void OnEnable()
	{
		if (PMNHGJLLNKH())
		{
			EHDBFLGLKEE();
		}
	}

	protected void Update()
	{
		if (isLoop)
		{
			if (HPIHJEBNDCC > loopInterval)
			{
				HPIHJEBNDCC = 0f;
				EHDBFLGLKEE();
			}
			else
			{
				HPIHJEBNDCC += Time.deltaTime;
			}
		}
	}

	public void PADJHECFOCO()
	{
		EHDBFLGLKEE();
	}

	public virtual void OFCHJEBIIKP()
	{
	}

	protected virtual bool PMNHGJLLNKH()
	{
		if (IsPreload)
		{
			return AudioChecker.IMEHFOJFKKB != null;
		}
		return true;
	}
}
