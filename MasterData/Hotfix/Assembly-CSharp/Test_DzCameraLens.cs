using DarkSpace;
using UnityEngine;

public class Test_DzCameraLens : MonoBehaviour
{
	public bool m_Flag;

	public DzCameraSettingData MDzCameraSettingData = new DzCameraSettingData();

	public bool IsEnable;

	public OGOEBMNDMNN Focus;

	public float Lens;

	public float Range;

	public uint m_EventId = 1110014u;

	private void Update()
	{
		HLIBOIPAFEF();
	}

	private void Start()
	{
	}

	private void HLIBOIPAFEF()
	{
		if (m_Flag)
		{
			m_Flag = false;
			MDzCameraSettingData.Distance = Lens;
			MDzCameraSettingData.FocusType = OGOEBMNDMNN.Player;
			DMAIBPDOCDD.OAENGIFIFHA.OPHOAJDFPLO(MDzCameraSettingData);
		}
	}
}
