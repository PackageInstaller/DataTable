using UnityEngine;

namespace LobbyMinigame.PlatformJump;

[ExecuteAlways]
public class LobbyPlatformJumpWarFogController : MonoBehaviour
{
	private Material NNGIDJNFMPL;

	public Camera mainCamera;

	public Transform player;

	public ParticleSystem effectNode;

	public void OJEFHDLFKOP(float FOONBLCOMJB)
	{
		if (NNGIDJNFMPL != null && player != null && mainCamera != null)
		{
			float num = NNGIDJNFMPL.GetFloat("_HoleScale");
			NNGIDJNFMPL.SetFloat("_HoleScale", num + FOONBLCOMJB);
		}
	}

	public LobbyPlatformJumpWarFogController()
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

	private void Update()
	{
		if (NNGIDJNFMPL != null && player != null && mainCamera != null)
		{
			Vector3 vector = mainCamera.WorldToViewportPoint(player.position);
			NNGIDJNFMPL.SetVector("_PlayerScreenPos", new Vector4(vector.x, vector.y, 0f, 0f));
		}
	}

	private void OnEnable()
	{
		if (mainCamera == null)
		{
			Debug.LogError("没有设置主相机");
		}
		if (player == null)
		{
			Debug.LogError("没有设置玩家");
		}
		if (effectNode == null)
		{
			Debug.LogError("没有设置特效节点");
		}
		if (!(effectNode != null))
		{
			return;
		}
		ParticleSystemRenderer component = effectNode.GetComponent<ParticleSystemRenderer>();
		NNGIDJNFMPL = component.material;
		if (NNGIDJNFMPL != null)
		{
			Shader shader = NNGIDJNFMPL.shader;
			if (shader != null && shader.name != "gf_shader/vfx/gf_vfx_pixelization")
			{
				Debug.LogError("材质球不是战争迷雾的 shader: gf_shader/vfx/gf_vfx_pixelization");
			}
			if (!NNGIDJNFMPL.IsKeywordEnabled("_USE_WAR_FOG"))
			{
				Debug.LogError("材质球没有开启 相机战争迷雾");
			}
		}
	}
}
