using UnityEngine;
using UnityEngine.UI;

namespace GFUI;

[ExecuteInEditMode]
public class GradientImage : Image
{
	public enum LFODEJDEPNA
	{
		None,
		Horizontal,
		Vertical,
		Diagonal
	}

	public Color topLeft = Color.white;

	public Color topRight = Color.white;

	public Color bottomLeft = Color.white;

	public Color bottomRight = Color.white;

	public LFODEJDEPNA selectedPreset;

	protected override void OnPopulateMesh(VertexHelper IMKMEEMFBJP)
	{
		base.OnPopulateMesh(IMKMEEMFBJP);
		LECIJFMDKLC(IMKMEEMFBJP);
	}

	private void LECIJFMDKLC(VertexHelper IMKMEEMFBJP)
	{
		if (IMKMEEMFBJP.currentVertCount == 4)
		{
			UIVertex vertex = default;
			IMKMEEMFBJP.PopulateUIVertex(ref vertex, 0);
			vertex.color = bottomLeft;
			IMKMEEMFBJP.SetUIVertex(vertex, 0);
			IMKMEEMFBJP.PopulateUIVertex(ref vertex, 1);
			vertex.color = topLeft;
			IMKMEEMFBJP.SetUIVertex(vertex, 1);
			IMKMEEMFBJP.PopulateUIVertex(ref vertex, 2);
			vertex.color = topRight;
			IMKMEEMFBJP.SetUIVertex(vertex, 2);
			IMKMEEMFBJP.PopulateUIVertex(ref vertex, 3);
			vertex.color = bottomRight;
			IMKMEEMFBJP.SetUIVertex(vertex, 3);
		}
	}

	public void GNGCEHLGENF(Color DEMILDDLMBN)
	{
		topLeft = DEMILDDLMBN;
		bottomLeft = DEMILDDLMBN;
		SetVerticesDirty();
	}

	public void BNAJILHLEOK(Color DEMILDDLMBN)
	{
		topLeft = DEMILDDLMBN;
		topRight = DEMILDDLMBN;
		SetVerticesDirty();
	}

	public void MIGENPBFKMB(Color MDANKFBCFDK, Color KOKKONFAHHP)
	{
		topLeft = MDANKFBCFDK;
		bottomLeft = MDANKFBCFDK;
		topRight = KOKKONFAHHP;
		bottomRight = KOKKONFAHHP;
		SetVerticesDirty();
	}

	public void CICNCDLKMKG(Color KDHJFMDMCJL, Color IGJGHHLJMPM, Color PGBFJPBLACJ, Color BHDPFMPIBEL)
	{
		topLeft = KDHJFMDMCJL;
		topRight = IGJGHHLJMPM;
		bottomLeft = PGBFJPBLACJ;
		bottomRight = BHDPFMPIBEL;
		SetVerticesDirty();
	}

	public void FEGKDINFCCK(Color DEMILDDLMBN)
	{
		topRight = DEMILDDLMBN;
		bottomRight = DEMILDDLMBN;
		SetVerticesDirty();
	}

	public void EBIGGBKBDGE(Color DEMILDDLMBN)
	{
		bottomLeft = DEMILDDLMBN;
		bottomRight = DEMILDDLMBN;
		SetVerticesDirty();
	}

	public void MDCHFJMKDHC(Color DEMILDDLMBN)
	{
		topLeft = DEMILDDLMBN;
		topRight = DEMILDDLMBN;
		bottomLeft = DEMILDDLMBN;
		bottomRight = DEMILDDLMBN;
		SetVerticesDirty();
	}

	public void OKMODIMOLPC(Color CFNDFBIBMJE, Color KJAICMGBEOB)
	{
		topLeft = CFNDFBIBMJE;
		topRight = CFNDFBIBMJE;
		bottomLeft = KJAICMGBEOB;
		bottomRight = KJAICMGBEOB;
		SetVerticesDirty();
	}
}
