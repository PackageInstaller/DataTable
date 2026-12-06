using System;
using UnityEngine;

namespace FireLineOut.Logic;

public class FLOCollisionMono : MonoBehaviour
{
	[NonSerialized]
	public MLMFPGBHAHP CollisionType;

	private JMKLFMHKNJN JKCLOPALKDE;

	public JMKLFMHKNJN PJOPLFMLOPC()
	{
		return JKCLOPALKDE;
	}

	public void ELCCPFJHCDN(float MJJMDPKGPJC)
	{
		Collider component = GetComponent<Collider>();
		if (component != null)
		{
			if (component is BoxCollider)
			{
				((BoxCollider)component).size = new Vector3(MJJMDPKGPJC, MJJMDPKGPJC, MJJMDPKGPJC);
			}
			else if (component is SphereCollider)
			{
				((SphereCollider)component).radius = MJJMDPKGPJC;
			}
		}
	}

	private void OnTriggerExit(Collider FAGMGGJEEDO)
	{
		FLOCollisionMono component = FAGMGGJEEDO.transform.GetComponent<FLOCollisionMono>();
		if (component == null)
		{
			return;
		}
		if (CollisionType == MLMFPGBHAHP.Collision && component.CollisionType == MLMFPGBHAHP.Collision)
		{
			if (PJOPLFMLOPC() is OCGAJBLMNAC && component.PJOPLFMLOPC() is OPOOFCOIBAB && component.PJOPLFMLOPC().AFBJKPILLPH == JNJPLOALDLK.Monster_Bullet)
			{
				(PJOPLFMLOPC() as OCGAJBLMNAC).MPIGHGAAMEC(KPAGNDNEIEI: false);
			}
			else if (PJOPLFMLOPC() is GBKHJPLILON && component.PJOPLFMLOPC() is GBKHJPLILON)
			{
				JNKAJMAIKBE.ALCGFNOOONF(PJOPLFMLOPC() as GBKHJPLILON, component.PJOPLFMLOPC() as GBKHJPLILON, NABMCNJNNHG.Exit);
			}
		}
		else if (CollisionType == MLMFPGBHAHP.BuffArea && component.CollisionType == MLMFPGBHAHP.Collision)
		{
			if (PJOPLFMLOPC() is INHJPGOGOIJ)
			{
				JNKAJMAIKBE.KCCGDBBFHLP(PJOPLFMLOPC() as INHJPGOGOIJ, component.PJOPLFMLOPC(), NABMCNJNNHG.Exit);
			}
			else if (PJOPLFMLOPC() is PKGENPEBIBC)
			{
				JNKAJMAIKBE.MECLEPFIDGI(PJOPLFMLOPC() as PKGENPEBIBC, component.PJOPLFMLOPC(), NABMCNJNNHG.Exit);
			}
		}
	}

	public void HKIHEJNODJG(JMKLFMHKNJN HLENOEFFOKD)
	{
		JKCLOPALKDE = HLENOEFFOKD;
	}

	private void OnTriggerEnter(Collider FAGMGGJEEDO)
	{
		FLOCollisionMono component = FAGMGGJEEDO.transform.GetComponent<FLOCollisionMono>();
		if (component == null)
		{
			return;
		}
		JMKLFMHKNJN jMKLFMHKNJN = PJOPLFMLOPC();
		if (CollisionType == MLMFPGBHAHP.Collision && component.CollisionType == MLMFPGBHAHP.Collision)
		{
			if (jMKLFMHKNJN is GBKHJPLILON && component.PJOPLFMLOPC() is OPOOFCOIBAB && (component.PJOPLFMLOPC().AFBJKPILLPH == JNJPLOALDLK.Player_Bullet || component.PJOPLFMLOPC().AFBJKPILLPH == JNJPLOALDLK.ResultProject))
			{
				JNKAJMAIKBE.MDFPLAOLDFE(PJOPLFMLOPC() as GBKHJPLILON, component.PJOPLFMLOPC() as OPOOFCOIBAB);
			}
			else if (jMKLFMHKNJN is OCGAJBLMNAC && component.PJOPLFMLOPC() is OPOOFCOIBAB && component.PJOPLFMLOPC().AFBJKPILLPH == JNJPLOALDLK.Monster_Bullet)
			{
				(PJOPLFMLOPC() as OCGAJBLMNAC).MPIGHGAAMEC(KPAGNDNEIEI: true);
				JNKAJMAIKBE.CFLIKNPBHAI(PJOPLFMLOPC() as OCGAJBLMNAC, component.PJOPLFMLOPC() as OPOOFCOIBAB);
			}
			else if (PJOPLFMLOPC() is OCGAJBLMNAC && component.PJOPLFMLOPC() is GBKHJPLILON)
			{
				JNKAJMAIKBE.FEPOCFGGPMF(PJOPLFMLOPC() as OCGAJBLMNAC, component.PJOPLFMLOPC() as GBKHJPLILON);
			}
			else if (PJOPLFMLOPC() is OPOOFCOIBAB && component.PJOPLFMLOPC() is OPOOFCOIBAB)
			{
				JNKAJMAIKBE.MDJEODONIHJ(PJOPLFMLOPC() as OPOOFCOIBAB, component.PJOPLFMLOPC() as OPOOFCOIBAB);
			}
			else if (PJOPLFMLOPC() is GBKHJPLILON && component.PJOPLFMLOPC() is GBKHJPLILON)
			{
				JNKAJMAIKBE.ALCGFNOOONF(PJOPLFMLOPC() as GBKHJPLILON, component.PJOPLFMLOPC() as GBKHJPLILON, NABMCNJNNHG.Enter);
			}
		}
		else if (CollisionType == MLMFPGBHAHP.PickUpDrop && component.CollisionType == MLMFPGBHAHP.Collision)
		{
			if (jMKLFMHKNJN is OCGAJBLMNAC && component.PJOPLFMLOPC() is JOEGAOOCEIA)
			{
				JNKAJMAIKBE.LHBDMJFEFFG(PJOPLFMLOPC() as OCGAJBLMNAC, component.PJOPLFMLOPC() as JOEGAOOCEIA);
			}
		}
		else if (CollisionType == MLMFPGBHAHP.BuffArea && component.CollisionType == MLMFPGBHAHP.Collision)
		{
			if (jMKLFMHKNJN is INHJPGOGOIJ)
			{
				JNKAJMAIKBE.KCCGDBBFHLP(PJOPLFMLOPC() as INHJPGOGOIJ, component.PJOPLFMLOPC(), NABMCNJNNHG.Enter);
			}
			else if (jMKLFMHKNJN is PKGENPEBIBC)
			{
				JNKAJMAIKBE.MECLEPFIDGI(PJOPLFMLOPC() as PKGENPEBIBC, component.PJOPLFMLOPC(), NABMCNJNNHG.Enter);
			}
		}
	}

	private void OnTriggerStay(Collider FAGMGGJEEDO)
	{
		FLOCollisionMono component = FAGMGGJEEDO.transform.GetComponent<FLOCollisionMono>();
		if (component == null)
		{
			return;
		}
		if (CollisionType == MLMFPGBHAHP.Collision && component.CollisionType == MLMFPGBHAHP.Collision)
		{
			if (PJOPLFMLOPC() is GBKHJPLILON && component.PJOPLFMLOPC() is GBKHJPLILON)
			{
				JNKAJMAIKBE.ALCGFNOOONF(PJOPLFMLOPC() as GBKHJPLILON, component.PJOPLFMLOPC() as GBKHJPLILON, NABMCNJNNHG.Stay);
			}
		}
		else if (CollisionType == MLMFPGBHAHP.PickUpDrop && component.CollisionType == MLMFPGBHAHP.Collision)
		{
			if (PJOPLFMLOPC() is OCGAJBLMNAC && component.PJOPLFMLOPC() is JOEGAOOCEIA)
			{
				JNKAJMAIKBE.LHBDMJFEFFG(PJOPLFMLOPC() as OCGAJBLMNAC, component.PJOPLFMLOPC() as JOEGAOOCEIA);
			}
		}
		else if (CollisionType == MLMFPGBHAHP.BuffArea && component.CollisionType == MLMFPGBHAHP.Collision)
		{
			if (PJOPLFMLOPC() is INHJPGOGOIJ)
			{
				JNKAJMAIKBE.KCCGDBBFHLP(PJOPLFMLOPC() as INHJPGOGOIJ, component.PJOPLFMLOPC(), NABMCNJNNHG.Stay);
			}
			else if (PJOPLFMLOPC() is PKGENPEBIBC)
			{
				JNKAJMAIKBE.MECLEPFIDGI(PJOPLFMLOPC() as PKGENPEBIBC, component.PJOPLFMLOPC(), NABMCNJNNHG.Stay);
			}
		}
		else if (CollisionType == MLMFPGBHAHP.Collision && component.CollisionType == MLMFPGBHAHP.Collision && PJOPLFMLOPC() is OCGAJBLMNAC && component.PJOPLFMLOPC() is GBKHJPLILON)
		{
			JNKAJMAIKBE.FEPOCFGGPMF(PJOPLFMLOPC() as OCGAJBLMNAC, component.PJOPLFMLOPC() as GBKHJPLILON);
		}
	}

	public FLOCollisionMono()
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
}
