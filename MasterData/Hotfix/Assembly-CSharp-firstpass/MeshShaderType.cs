using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "E3D/CreatMeshShadersData")]
public class MeshShaderType : ScriptableObject
{
	public float brushSize = 10f;

	public float brushStronger = 0.5f;

	public int brushOrthValue = 2;

	public bool showUV;

	public bool paintUseUV2;

	[SerializeField]
	public int textureIndex;

	public int brushIndex;

	[HideInInspector]
	public bool isPaint;

	[HideInInspector]
	public bool lastIsPaint;

	[SerializeField]
	public List<string> layers = new List<string>();

	[SerializeField]
	public List<CustomData> shaders = new List<CustomData>();

	public List<CustomData> CMBNMFBEHDL(List<CustomData> JPFCMHEDDEJ)
	{
		shaders.Clear();
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			shaders.Add(JPFCMHEDDEJ.get_Item(i));
		}
		return shaders;
	}

	public List<string> FBABOLOPEJP(List<string> JPFCMHEDDEJ)
	{
		layers.Clear();
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			layers.Add(JPFCMHEDDEJ.get_Item(i));
		}
		return layers;
	}
}
