using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Expression;

public class CubismExpressionController : MonoBehaviour, KKAGGKILCDO, MFIGAOFMPGC
{
	[SerializeField]
	public CubismExpressionList ExpressionsList;

	private CubismModel MNEODOOAINF;

	private List<CubismPlayingExpression> DHFPGPGBBBD = new List<CubismPlayingExpression>();

	[SerializeField]
	public int CurrentExpressionIndex = -1;

	private int LEMKHEPGNHB = -1;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	[HideInInspector]
	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public int FHLFFMNNOAP => GLLHDGPCJGC.HNMCCCDFKGG;

	public bool CHNIADMGAJM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public int MNNDECMOKMC => FHLFFMNNOAP;

	public void IFEOEGOLKAI(bool GJJLGOCDMBK)
	{
		if (!enabled || MNEODOOAINF == null)
		{
			return;
		}
		if (CurrentExpressionIndex != LEMKHEPGNHB)
		{
			BIEPMCECGKN();
		}
		for (int i = 0; i < DHFPGPGBBBD.Count; i++)
		{
			CubismPlayingExpression cubismPlayingExpression = DHFPGPGBBBD.get_Item(i);
			if (GJJLGOCDMBK)
			{
				if (cubismPlayingExpression.ExpressionEndTime > 0f)
				{
					cubismPlayingExpression.ExpressionUserTime = Time.deltaTime + cubismPlayingExpression.FadeOutTime;
				}
				else
				{
					cubismPlayingExpression.ExpressionUserTime = cubismPlayingExpression.FadeInTime;
				}
			}
			else
			{
				cubismPlayingExpression.ExpressionUserTime += Time.deltaTime;
			}
			float num = ((Mathf.Abs(cubismPlayingExpression.FadeInTime) < float.Epsilon) ? 1f : HGINAGLNFHG.BMOCBEHNNFG(cubismPlayingExpression.ExpressionUserTime / cubismPlayingExpression.FadeInTime));
			float num2 = ((Mathf.Abs(cubismPlayingExpression.ExpressionEndTime) < float.Epsilon || cubismPlayingExpression.ExpressionEndTime < 0f) ? 1f : HGINAGLNFHG.BMOCBEHNNFG((cubismPlayingExpression.ExpressionEndTime - cubismPlayingExpression.ExpressionUserTime) / cubismPlayingExpression.FadeOutTime));
			cubismPlayingExpression.Weight = num * num2;
			for (int j = 0; j < cubismPlayingExpression.Destinations.Length; j++)
			{
				if (!(cubismPlayingExpression.Destinations[j] == null))
				{
					switch (cubismPlayingExpression.Blend[j])
					{
					case BCECNHDJHND.Additive:
						cubismPlayingExpression.Destinations[j].PDDPJIANEBN(cubismPlayingExpression.Value[j], cubismPlayingExpression.Weight);
						break;
					case BCECNHDJHND.Multiply:
						cubismPlayingExpression.Destinations[j].JEPNGMJACDD(cubismPlayingExpression.Value[j], cubismPlayingExpression.Weight);
						break;
					case BCECNHDJHND.Override:
						cubismPlayingExpression.Destinations[j].Value = cubismPlayingExpression.Destinations[j].Value * (1f - cubismPlayingExpression.Weight) + cubismPlayingExpression.Value[j] * cubismPlayingExpression.Weight;
						break;
					}
				}
			}
			DHFPGPGBBBD.set_Item(i, cubismPlayingExpression);
		}
		for (int num3 = DHFPGPGBBBD.Count - 1; num3 >= 0; num3--)
		{
			if (!(DHFPGPGBBBD.get_Item(num3).Weight > 0f))
			{
				DHFPGPGBBBD.RemoveAt(num3);
			}
		}
	}

	public void OAGPFHBGKLJ()
	{
	}

	private void LateUpdate()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB() && !PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	public int CMHGEDJMCAC(string HPFGNIGNJHB)
	{
		if (ExpressionsList != null)
		{
			for (int i = 0; i < ExpressionsList.CubismExpressionObjects.Length; i++)
			{
				CubismExpressionData cubismExpressionData = ExpressionsList.CubismExpressionObjects[i];
				if (!string.IsNullOrEmpty(HPFGNIGNJHB))
				{
					if (cubismExpressionData.Name.ToLower().Contains(HPFGNIGNJHB.ToLower()))
					{
						return i;
					}
				}
				else if (cubismExpressionData.Name.Contains("Idle"))
				{
					return i;
				}
			}
		}
		return 0;
	}

	private void OnEnable()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB())
		{
			MNEODOOAINF = this.EJMBEPBDDBH();
			PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
		}
	}

	public void IFEOEGOLKAI()
	{
		IFEOEGOLKAI(GJJLGOCDMBK: false);
	}

	public void OFBIIGDOPMB(CubismPlayingExpression NPJCEBMPGEN)
	{
		float num = ((Mathf.Abs(NPJCEBMPGEN.FadeInTime) < float.Epsilon) ? 1f : HGINAGLNFHG.BMOCBEHNNFG(NPJCEBMPGEN.ExpressionUserTime / NPJCEBMPGEN.FadeInTime));
		float num2 = ((Mathf.Abs(NPJCEBMPGEN.ExpressionEndTime) < float.Epsilon || NPJCEBMPGEN.ExpressionEndTime < 0f) ? 1f : HGINAGLNFHG.BMOCBEHNNFG((NPJCEBMPGEN.ExpressionEndTime - NPJCEBMPGEN.ExpressionUserTime) / NPJCEBMPGEN.FadeOutTime));
		NPJCEBMPGEN.Weight = num * num2;
		for (int i = 0; i < NPJCEBMPGEN.Destinations.Length; i++)
		{
			if (!(NPJCEBMPGEN.Destinations[i] == null))
			{
				switch (NPJCEBMPGEN.Blend[i])
				{
				case BCECNHDJHND.Additive:
					NPJCEBMPGEN.Destinations[i].PDDPJIANEBN(NPJCEBMPGEN.Value[i], NPJCEBMPGEN.Weight);
					break;
				case BCECNHDJHND.Multiply:
					NPJCEBMPGEN.Destinations[i].JEPNGMJACDD(NPJCEBMPGEN.Value[i], NPJCEBMPGEN.Weight);
					break;
				case BCECNHDJHND.Override:
					NPJCEBMPGEN.Destinations[i].Value = NPJCEBMPGEN.Destinations[i].Value * (1f - NPJCEBMPGEN.Weight) + NPJCEBMPGEN.Value[i] * NPJCEBMPGEN.Weight;
					break;
				}
			}
		}
	}

	private void Awake()
	{
		enabled = false;
	}

	public bool MGMDPMPFPFI()
	{
		if (DHFPGPGBBBD.Count > 0)
		{
			return DHFPGPGBBBD.get_Item(DHFPGPGBBBD.Count - 1).Weight >= 1f;
		}
		return true;
	}

	public void ENFDEJOPOJN()
	{
		if (DHFPGPGBBBD != null && DHFPGPGBBBD.Count > 0)
		{
			DHFPGPGBBBD.Clear();
		}
	}

	public CubismPlayingExpression JMCICFJFMGP(int JFDBEBMJNEE)
	{
		if (MNEODOOAINF == null)
		{
			MNEODOOAINF = this.EJMBEPBDDBH();
		}
		return CubismPlayingExpression.CPHAJOBJLKL(MNEODOOAINF, ExpressionsList.CubismExpressionObjects[JFDBEBMJNEE]);
	}

	public void EADLCGFOODK()
	{
		if (!enabled)
		{
			return;
		}
		float num = 1f / 60f;
		if (MNEODOOAINF == null)
		{
			MNEODOOAINF = this.EJMBEPBDDBH();
		}
		if (CurrentExpressionIndex != LEMKHEPGNHB)
		{
			BIEPMCECGKN();
		}
		bool flag = false;
		for (int i = 0; i < DHFPGPGBBBD.Count; i++)
		{
			CubismPlayingExpression cubismPlayingExpression = DHFPGPGBBBD.get_Item(i);
			if (flag)
			{
				if (cubismPlayingExpression.ExpressionEndTime > 0f)
				{
					cubismPlayingExpression.ExpressionUserTime = num + cubismPlayingExpression.FadeOutTime;
				}
				else
				{
					cubismPlayingExpression.ExpressionUserTime = cubismPlayingExpression.FadeInTime;
				}
			}
			else
			{
				cubismPlayingExpression.ExpressionUserTime += num;
			}
			float num2 = ((Mathf.Abs(cubismPlayingExpression.FadeInTime) < float.Epsilon) ? 1f : HGINAGLNFHG.BMOCBEHNNFG(cubismPlayingExpression.ExpressionUserTime / cubismPlayingExpression.FadeInTime));
			float num3 = ((Mathf.Abs(cubismPlayingExpression.ExpressionEndTime) < float.Epsilon || cubismPlayingExpression.ExpressionEndTime < 0f) ? 1f : HGINAGLNFHG.BMOCBEHNNFG((cubismPlayingExpression.ExpressionEndTime - cubismPlayingExpression.ExpressionUserTime) / cubismPlayingExpression.FadeOutTime));
			cubismPlayingExpression.Weight = num2 * num3;
			for (int j = 0; j < cubismPlayingExpression.Destinations.Length; j++)
			{
				if (!(cubismPlayingExpression.Destinations[j] == null))
				{
					switch (cubismPlayingExpression.Blend[j])
					{
					case BCECNHDJHND.Additive:
						cubismPlayingExpression.Destinations[j].PDDPJIANEBN(cubismPlayingExpression.Value[j], cubismPlayingExpression.Weight);
						break;
					case BCECNHDJHND.Multiply:
						cubismPlayingExpression.Destinations[j].JEPNGMJACDD(cubismPlayingExpression.Value[j], cubismPlayingExpression.Weight);
						break;
					case BCECNHDJHND.Override:
						cubismPlayingExpression.Destinations[j].Value = cubismPlayingExpression.Destinations[j].Value * (1f - cubismPlayingExpression.Weight) + cubismPlayingExpression.Value[j] * cubismPlayingExpression.Weight;
						break;
					}
				}
			}
			DHFPGPGBBBD.set_Item(i, cubismPlayingExpression);
		}
		for (int num4 = DHFPGPGBBBD.Count - 1; num4 >= 0; num4--)
		{
			if (!(DHFPGPGBBBD.get_Item(num4).Weight > 0f))
			{
				DHFPGPGBBBD.RemoveAt(num4);
			}
		}
	}

	private void BIEPMCECGKN()
	{
		if (ExpressionsList == null || ExpressionsList.CubismExpressionObjects == null)
		{
			return;
		}
		LEMKHEPGNHB = CurrentExpressionIndex;
		if (DHFPGPGBBBD.Count > 0)
		{
			CubismPlayingExpression cubismPlayingExpression = DHFPGPGBBBD.get_Item(DHFPGPGBBBD.Count - 1);
			cubismPlayingExpression.ExpressionEndTime = cubismPlayingExpression.ExpressionUserTime + cubismPlayingExpression.FadeOutTime;
			DHFPGPGBBBD.set_Item(DHFPGPGBBBD.Count - 1, cubismPlayingExpression);
		}
		if (CurrentExpressionIndex >= 0 && CurrentExpressionIndex < ExpressionsList.CubismExpressionObjects.Length)
		{
			CubismPlayingExpression cubismPlayingExpression2 = CubismPlayingExpression.CPHAJOBJLKL(MNEODOOAINF, ExpressionsList.CubismExpressionObjects[CurrentExpressionIndex]);
			if (cubismPlayingExpression2 != null)
			{
				DHFPGPGBBBD.Add(cubismPlayingExpression2);
			}
		}
	}

	public void BPHKHLIPFPP()
	{
	}
}
