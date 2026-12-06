using UnityEngine;

public class DynamicBoneColliderBase : MonoBehaviour
{
	public enum BJCGCNEIDEE
	{
		X,
		Y,
		Z
	}

	public enum CBHOMDGGIMA
	{
		Outside,
		Inside
	}

	public BJCGCNEIDEE m_Direction = BJCGCNEIDEE.Y;

	public Vector3 m_Center = Vector3.zero;

	public CBHOMDGGIMA m_Bound;

	public virtual void KONGOCNKDFM(ref Vector3 ADNNJODAOPB, float HKEIAPBFPHC)
	{
	}
}
