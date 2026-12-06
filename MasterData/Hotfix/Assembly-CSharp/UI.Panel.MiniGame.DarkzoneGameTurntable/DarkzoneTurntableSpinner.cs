using UnityEngine;

namespace UI.Panel.MiniGame.DarkzoneGameTurntable;

public class DarkzoneTurntableSpinner : MonoBehaviour
{
	public float SpinnerRotateSpeed = 40f;

	public float Direction = 1f;

	private float DHGMFPJDFNG;

	public void MIBONJMIEJH(float KLAAIILAPBE)
	{
		float z = transform.eulerAngles.z;
		FBDPGDOINDK(z - KLAAIILAPBE);
	}

	public void FBDPGDOINDK(float KLAAIILAPBE)
	{
		DHGMFPJDFNG = Mathf.Repeat(KLAAIILAPBE, 360f);
		transform.rotation = Quaternion.Euler(0f, 0f, DHGMFPJDFNG);
	}

	public float HJFMEKNFHOF()
	{
		return DHGMFPJDFNG;
	}
}
