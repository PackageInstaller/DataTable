using System.Runtime.CompilerServices;
using UniRx;
using UnityEngine;

public class GFAnimatorHelper : MonoBehaviour
{
	private Animator IOLNINABNNA;

	public string IntegerName;

	[SerializeField]
	private int integer;

	public string IntegerName1;

	[SerializeField]
	private int integer1;

	public string TriggerName;

	[SerializeField]
	private int trigger;

	public string TriggerName1;

	[SerializeField]
	private int trigger1;

	[CompilerGenerated]
	private void NEFLODAMODC(int LMOJOLOLOCJ)
	{
		AJCJJBBPHFH(IntegerName1, LMOJOLOLOCJ);
	}

	private void AJCJJBBPHFH(string PNHMNBHLDEP, int GJINDJEGCCG)
	{
		if (!(null == IOLNINABNNA) && !string.IsNullOrWhiteSpace(PNHMNBHLDEP))
		{
			IOLNINABNNA.SetInteger(PNHMNBHLDEP, GJINDJEGCCG);
		}
	}

	[CompilerGenerated]
	private void GEOGNNIAJGI(int LMOJOLOLOCJ)
	{
		CIAEDPEJOJI(TriggerName, LMOJOLOLOCJ);
	}

	public GFAnimatorHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void JLDMAONKFPO(int LMOJOLOLOCJ)
	{
		CIAEDPEJOJI(TriggerName1, LMOJOLOLOCJ);
	}

	private void Awake()
	{
		IOLNINABNNA = gameObject.GetComponent<Animator>();
		this.ObserveEveryValueChanged((GFAnimatorHelper self) => self.integer).Subscribe((int LMOJOLOLOCJ) =>
		{
			AJCJJBBPHFH(IntegerName, LMOJOLOLOCJ);
		});
		this.ObserveEveryValueChanged((GFAnimatorHelper self) => self.integer1).Subscribe((int LMOJOLOLOCJ) =>
		{
			AJCJJBBPHFH(IntegerName1, LMOJOLOLOCJ);
		});
		this.ObserveEveryValueChanged((GFAnimatorHelper self) => self.trigger).Subscribe((int LMOJOLOLOCJ) =>
		{
			CIAEDPEJOJI(TriggerName, LMOJOLOLOCJ);
		});
		this.ObserveEveryValueChanged((GFAnimatorHelper self) => self.trigger1).Subscribe((int LMOJOLOLOCJ) =>
		{
			CIAEDPEJOJI(TriggerName1, LMOJOLOLOCJ);
		});
	}

	[CompilerGenerated]
	private void CANPJLDIGAE(int LMOJOLOLOCJ)
	{
		AJCJJBBPHFH(IntegerName, LMOJOLOLOCJ);
	}

	private void CIAEDPEJOJI(string PNHMNBHLDEP, int MGECHKNIMJO)
	{
		if (!(null == IOLNINABNNA) && !string.IsNullOrWhiteSpace(PNHMNBHLDEP))
		{
			if (MGECHKNIMJO.Equals(0))
			{
				IOLNINABNNA.ResetTrigger(PNHMNBHLDEP);
			}
			if (MGECHKNIMJO.Equals(1))
			{
				IOLNINABNNA.SetTrigger(PNHMNBHLDEP);
			}
		}
	}
}
