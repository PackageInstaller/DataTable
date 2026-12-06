using UnityEngine;

public class ElasticityEdge : MonoBehaviour
{
	[Header("弹力大小")]
	public float forceSize = 10f;

	private void OnTriggerStay2D(Collider2D BMALJDGNHOM)
	{
		GameObject gameObject = BMALJDGNHOM.gameObject;
		if (gameObject.CompareTag("Player"))
		{
			IGLGOCPCCMN(gameObject);
		}
	}

	private void IGLGOCPCCMN(GameObject PJIBLJBPEAO)
	{
		Vector3 lastPos = PJIBLJBPEAO.GetComponent<PlayerComponents>().lastPos;
		Vector3 vector = (PJIBLJBPEAO.transform.position - lastPos) * forceSize;
		PJIBLJBPEAO.GetComponent<Rigidbody2D>().AddForce(-vector, ForceMode2D.Impulse);
	}

	private void GLGDOBENLAI()
	{
	}
}
