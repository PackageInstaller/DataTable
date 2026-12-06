using UnityEngine;
using UnityEngine.UI;

namespace GF2.Audio.Debugger;

public class AudioVisualizationObject : MonoBehaviour
{
	public Text text;

	public Vector3 targetPos;

	public Camera camera;

	private Vector3 LECFINBNEIO = new Vector3(0f, 0.5f, 0f);

	private bool APIGPEMABDD;

	public bool ECACABAAFDJ
	{
		get
		{
			return APIGPEMABDD;
		}
		set
		{
			APIGPEMABDD = value;
			gameObject.SetActive(APIGPEMABDD);
		}
	}

	public string ODABMLGKIBL
	{
		get
		{
			if (text != null)
			{
				return text.text;
			}
			return string.Empty;
		}
		set
		{
			if (text != null)
			{
				text.text = value;
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		ODABMLGKIBL = string.Empty;
		camera = null;
	}

	public void FADKNEGGNHE()
	{
		if (AudioVisualizationDebugger.IMEHFOJFKKB == null || text == null)
		{
			return;
		}
		Camera camera = null;
		camera = ((!(this.camera == null)) ? this.camera : Camera.main);
		Camera camera2 = AudioVisualizationDebugger.IMEHFOJFKKB.MGMHNNGBGMA;
		RectTransform rectTransform = AudioVisualizationDebugger.IMEHFOJFKKB.transform as RectTransform;
		if (camera != null && camera2 != null && rectTransform != null)
		{
			Vector3 position = targetPos + LECFINBNEIO;
			Vector3 vector = camera.WorldToScreenPoint(position);
			if (vector.z > 0f)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(AudioVisualizationDebugger.IMEHFOJFKKB.LLNJHDNLCPB as RectTransform, vector, camera2, out var localPoint);
				transform.localPosition = localPoint;
				text.gameObject.SetActive(value: true);
			}
			else
			{
				text.gameObject.SetActive(value: false);
			}
		}
	}

	private void LateUpdate()
	{
		FADKNEGGNHE();
	}
}
