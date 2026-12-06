using UnityEngine;

namespace RootMotion.Dynamics;

[AddComponentMenu("Scripts/RootMotion.Dynamics/PuppetMaster/Muscle Collision Broadcaster")]
public class MuscleCollisionBroadcaster : MonoBehaviour
{
	[HideInInspector]
	public PuppetMaster puppetMaster;

	[HideInInspector]
	public int muscleIndex;

	private const string BOBFFGNPNKD = "OnMuscleHit";

	private const string GNFHDCOIJPI = "OnMuscleCollision";

	private const string GAFGIGOGDCM = "OnMuscleCollisionExit";

	private MuscleCollisionBroadcaster EEDDDMEKLIA;

	public void NHMNKCHKFHM(float EILCJBCKGLE, Vector3 KOIOGLNOFPH, Vector3 OPADFCOKLIM)
	{
		if (enabled)
		{
			BehaviourBase[] behaviours = puppetMaster.behaviours;
			for (int i = 0; i < behaviours.Length; i++)
			{
				behaviours[i].DIHCPDHPJNP(new CJIOMPGICEN(muscleIndex, EILCJBCKGLE, KOIOGLNOFPH, OPADFCOKLIM));
			}
		}
	}

	private void OnCollisionExit(Collision BMALJDGNHOM)
	{
		if (enabled && !(puppetMaster == null) && (!(Singleton<PuppetMasterSettings>.BJNGHCLFJAL != null) || Singleton<PuppetMasterSettings>.BJNGHCLFJAL.collisionExitMessages) && !COLCLFFJDDI(BMALJDGNHOM.collider) && !puppetMaster.muscles[muscleIndex].state.OKOMGEOFHIP)
		{
			BehaviourBase[] behaviours = puppetMaster.behaviours;
			for (int i = 0; i < behaviours.Length; i++)
			{
				behaviours[i].OIJHAILMHKG(new JBOBCMHHCCC(muscleIndex, BMALJDGNHOM));
			}
		}
	}

	private void OnCollisionStay(Collision BMALJDGNHOM)
	{
		if (enabled && !(puppetMaster == null) && (!(Singleton<PuppetMasterSettings>.BJNGHCLFJAL != null) || Singleton<PuppetMasterSettings>.BJNGHCLFJAL.collisionStayMessages) && !COLCLFFJDDI(BMALJDGNHOM.collider) && !puppetMaster.muscles[muscleIndex].state.OKOMGEOFHIP)
		{
			BehaviourBase[] behaviours = puppetMaster.behaviours;
			for (int i = 0; i < behaviours.Length; i++)
			{
				behaviours[i].PIDBCAOANON(new JBOBCMHHCCC(muscleIndex, BMALJDGNHOM, JJHDEFKKHEC: true));
			}
		}
	}

	private void OnCollisionEnter(Collision BMALJDGNHOM)
	{
		if (enabled && !(puppetMaster == null) && !COLCLFFJDDI(BMALJDGNHOM.collider) && !puppetMaster.muscles[muscleIndex].state.OKOMGEOFHIP)
		{
			BehaviourBase[] behaviours = puppetMaster.behaviours;
			for (int i = 0; i < behaviours.Length; i++)
			{
				behaviours[i].PIDBCAOANON(new JBOBCMHHCCC(muscleIndex, BMALJDGNHOM));
			}
		}
	}

	private bool COLCLFFJDDI(Collider EPCMFJADIGC)
	{
		return EPCMFJADIGC.transform.IsChildOf(puppetMaster.transform);
	}
}
