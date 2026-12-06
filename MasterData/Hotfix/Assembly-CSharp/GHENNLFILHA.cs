using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GHENNLFILHA : ScriptableRenderPass
{
	private string NPKCJGLOBCL;

	private Mesh IOHGFDFABMC;

	private Material HEJFHPENBOC;

	private const string PNKNBBOKAEK = "Assets/ShaderLab/GF2URP/WaterSystem/CausticDecal.shader";

	public void GCOIBHGFMOC()
	{
		FBLGOECNBDG.NCEJJOPECAA(HEJFHPENBOC);
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get(NPKCJGLOBCL);
		commandBuffer.Clear();
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		Vector3 position = GJCEDKMLBNI.cameraData.camera.transform.position;
		position.y = waterSystem.transform.position.y - 10f;
		float num = KW_CausticRendering.LodSettings.get_Item(waterSystem.CausticActiveLods - 1) * 2f;
		Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, new Vector3(num, 40f, num));
		HAEMLILFFLE(waterSystem);
		if (IOHGFDFABMC == null)
		{
			IOHGFDFABMC = CoreUtils.CreateCubeMesh(new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(0.5f, 0.5f, 0.5f));
		}
		commandBuffer.DrawMesh(IOHGFDFABMC, matrix, HEJFHPENBOC);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	public GHENNLFILHA(string NPKCJGLOBCL, RenderPassEvent MGLCICBAKGH)
	{
		this.NPKCJGLOBCL = NPKCJGLOBCL;
		renderPassEvent = MGLCICBAKGH;
	}

	private void HAEMLILFFLE(WaterSystem DEKKIBKMMJJ)
	{
		HEJFHPENBOC.SetFloat("KW_CaustisStrength", DEKKIBKMMJJ.CausticStrength);
		float num = 1f - (float)(Mathf.RoundToInt(Mathf.Log((float)DEKKIBKMMJJ.FFT_SimulationSize, 2f)) - 5) / 4f;
		if (DEKKIBKMMJJ.UseCausticDispersion && num > 0.1f)
		{
			HEJFHPENBOC.EnableKeyword("USE_DISPERSION");
			num = Mathf.Lerp(num * 0.25f, num, (float)DEKKIBKMMJJ.CausticTextureSize / 1024f);
			HEJFHPENBOC.SetFloat("KW_CausticDispersionStrength", num);
		}
		else
		{
			HEJFHPENBOC.DisableKeyword("USE_DISPERSION");
		}
	}

	public void EKAFLOPAEEJ()
	{
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		if (HEJFHPENBOC == null)
		{
			HEJFHPENBOC = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/CausticDecal.shader");
		}
		else if (HEJFHPENBOC.shader == null || HEJFHPENBOC.shader.name == "Hidden/InternalErrorShader")
		{
			if (waterSystem.waterSharedMaterials.Contains(HEJFHPENBOC))
			{
				waterSystem.waterSharedMaterials.Remove(HEJFHPENBOC);
			}
			HEJFHPENBOC = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/CausticDecal.shader");
		}
		if (!waterSystem.waterSharedMaterials.Contains(HEJFHPENBOC))
		{
			waterSystem.waterSharedMaterials.Add(HEJFHPENBOC);
		}
	}
}
