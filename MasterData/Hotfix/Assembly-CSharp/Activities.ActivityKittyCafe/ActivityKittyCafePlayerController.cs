using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Activities.ActivityKittyCafe;

public class ActivityKittyCafePlayerController : ActivityKittyCafeManagerBase
{
	public float MoveInterval;

	private AJKNCHEJGEA HAENBBJNFBG;

	private ActivityKittyCafePlayer JJBJEDJJLEN => MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.IOJEAFJFLEL;

	private Vector3 OPCJOLMLBKO()
	{
		return GFInput.mousePosition;
	}

	private bool HNDOKCGBHBJ()
	{
		Vector3 vector = OPCJOLMLBKO();
		if (vector == default(Vector3))
		{
			return false;
		}
		if (Camera.main == null)
		{
			return false;
		}
		if (!GFInput.GetMouseButtonDown(0))
		{
			return false;
		}
		if (null == EventSystem.current)
		{
			return false;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = vector;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = list.get_Item(i).gameObject;
			if (gameObject != null && gameObject.TryGetComponent<UIBehaviour>(out var _))
			{
				return true;
			}
		}
		return false;
	}

	public ActivityKittyCafePlayerController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void DAMHNCJJPNJ(Vector3 HENACIEJGML, bool LOKPBNJMHMJ)
	{
		Vector3 vector = HIKLNHAGKLD(HENACIEJGML);
		if (vector != default(Vector3))
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.KPKLHJOAEHN(vector, CAIHPBAGPOP: true, MCNKJAJDENO, LOKPBNJMHMJ);
			BBBMAOBOJMP();
		}
	}

	private void HJOMAIMKKMO(object BPNAMLNEDMJ)
	{
	}

	public void COMMCIFKOFA(bool JLDANEKNAAH)
	{
		JJBJEDJJLEN.FPNPPHIPMGF(JLDANEKNAAH);
	}

	private bool AGLNCOHJFDO()
	{
		if (EDJAJGJBJBE() != default(Vector2))
		{
			return true;
		}
		if (!GFInput.GetMouseButtonDown(0))
		{
			return false;
		}
		return true;
	}

	public void KEMKEJJOGFH(ActivityKittycafe2ArticleModel CJOFCHKDNGO)
	{
		Vector3 vector = CJOFCHKDNGO.EMJKLFHGECA();
		if (!(vector == Vector3.zero))
		{
			Vector3 hENACIEJGML = Camera.main.WorldToScreenPoint(vector);
			DAMHNCJJPNJ(hENACIEJGML, LOKPBNJMHMJ: true);
		}
	}

	private void BBBMAOBOJMP()
	{
		HAENBBJNFBG?.OFCHJEBIIKP();
		HAENBBJNFBG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(MoveInterval, HJOMAIMKKMO);
	}

	private Vector3 HIKLNHAGKLD(Vector3 HENACIEJGML)
	{
		if (!Physics.Raycast(Camera.main.ScreenPointToRay(HENACIEJGML), out var hitInfo, 1000f, LayerMask.GetMask("Ground")))
		{
			return default;
		}
		if (hitInfo.transform.name == "BG")
		{
			return BLCNHDLLAAJ(hitInfo.point);
		}
		return hitInfo.point;
	}

	private Vector3 MNNNDFNCKEF()
	{
		Vector2 vector = EDJAJGJBJBE();
		Vector3 position = JJBJEDJJLEN.DIGBPALPCIE() + new Vector3(vector.x, vector.y, 0f);
		return Camera.main.WorldToScreenPoint(position);
	}

	private Vector3 BLCNHDLLAAJ(Vector3 CFNDEBBKLNO)
	{
		CFNDEBBKLNO.z = -0.5f;
		if (Physics.CapsuleCast(CFNDEBBKLNO, CFNDEBBKLNO + Vector3.back * 2f, 0.1f, Vector3.down, out var hitInfo, 1000f, LayerMask.GetMask("Ground")))
		{
			return hitInfo.point;
		}
		if (Physics.CapsuleCast(CFNDEBBKLNO, CFNDEBBKLNO + Vector3.back * 2f, 0.1f, Vector3.up, out hitInfo, 1000f, LayerMask.GetMask("Ground")))
		{
			return hitInfo.point;
		}
		return default;
	}

	public override void HIMGLOBHPPI()
	{
		if (!PFMHPPDIINL)
		{
			return;
		}
		base.HIMGLOBHPPI();
		if (!(JJBJEDJJLEN == null) && !HNDOKCGBHBJ() && AGLNCOHJFDO())
		{
			bool lOKPBNJMHMJ = false;
			Vector3 hENACIEJGML;
			if (EDJAJGJBJBE() != default(Vector2))
			{
				hENACIEJGML = MNNNDFNCKEF();
			}
			else
			{
				hENACIEJGML = OPCJOLMLBKO();
				lOKPBNJMHMJ = true;
			}
			DAMHNCJJPNJ(hENACIEJGML, lOKPBNJMHMJ);
		}
	}

	private void MCNKJAJDENO(bool BPNAMLNEDMJ)
	{
		JJBJEDJJLEN.ONPFOOLAIIL();
	}

	private Vector2 EDJAJGJBJBE()
	{
		return new Vector2(GFInput.GetAxisRaw("Horizontal"), GFInput.GetAxisRaw("Vertical")).normalized / 10f * MFACDEPEBID.LOPKPOIIHDF;
	}
}
