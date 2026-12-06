using System.Collections.Generic;
using System.Xml;
using UnityEngine;

[AddComponentMenu("怪物编辑/添加怪物")]
[ExecuteInEditMode]
public class EnemyElement : MonoBehaviour, INOIBBANPPM
{
	public int m_BornGunType;

	public int ID;

	public Vector3 myRotation;

	public List<int> GroupIDs = new List<int>();

	public List<int> ExpandWaveIDs = new List<int>();

	public string GroupName = "EnemyGroup";

	public bool PreDeploymentDisplay;

	public uint gridId;

	public GameObject roleObj;

	public bool isForbidStageBalance;

	public bool isBonusMonster;

	public bool isMulti;

	public bool showDeadCamera;

	public uint modification;

	public uint expandSkill;

	public uint elementId = 1u;

	public uint showCamp;

	public bool ShowKill;

	public uint deadPerformance;

	public bool ShowBossBloodBar;

	public PDNMCEHADIN mTargetTag;

	public bool StateForShow;

	public string specifyId = string.Empty;

	public int Guardradius;

	public bool IsRandom;

	public List<uint> RandomIdList = new List<uint>();

	public List<int> RandomWeight = new List<int>();

	private Vector3 NECKPKCEBJM = new Vector3(0f, -90f, 0f);

	public XmlElement DMCHJPCBMNL(XmlDocument JLAKIDBEJPC, string IOHGPCEDBGC = "EnemyGroup")
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Element");
		xmlElement.SetAttribute("born_gun_type", m_BornGunType.ToString());
		xmlElement.SetAttribute("ID", ID.ToString());
		xmlElement.SetAttribute("Rotation", BGADNFOJNHM(myRotation).ToString("G4"));
		xmlElement.SetAttribute("GridID", gridId.ToString());
		XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("GroupRoot");
		xmlElement.AppendChild(xmlElement2);
		for (int i = 0; i < GroupIDs.Count; i++)
		{
			XmlElement xmlElement3 = JLAKIDBEJPC.CreateElement("GroupID");
			xmlElement3.SetAttribute("ID", GroupIDs.get_Item(i).ToString());
			xmlElement2.AppendChild(xmlElement3);
			XmlElement xmlElement4 = JLAKIDBEJPC.CreateElement("ExpandWaveId");
			int num = 0;
			if (ExpandWaveIDs.Count - 1 >= i)
			{
				num = ExpandWaveIDs.get_Item(i);
			}
			xmlElement4.SetAttribute("ID", num.ToString());
			xmlElement2.AppendChild(xmlElement4);
			XmlElement xmlElement5 = JLAKIDBEJPC.CreateElement("GroupName");
			xmlElement5.SetAttribute("Name", IOHGPCEDBGC);
			xmlElement2.AppendChild(xmlElement5);
		}
		xmlElement.SetAttribute("IsMulti", isMulti.ToString());
		xmlElement.SetAttribute("IsForbidStageBalance", isForbidStageBalance.ToString());
		xmlElement.SetAttribute("IsBonusMonster", isBonusMonster.ToString());
		xmlElement.SetAttribute("ShowDeadCamera", showDeadCamera.ToString());
		xmlElement.SetAttribute("Modification", modification.ToString());
		xmlElement.SetAttribute("DeadPerformance", deadPerformance.ToString());
		xmlElement.SetAttribute("ShowBossBloodBar", ShowBossBloodBar.ToString());
		int num2 = (int)mTargetTag;
		xmlElement.SetAttribute("ShowEnemyCriTag", num2.ToString());
		xmlElement.SetAttribute("Element", elementId.ToString());
		xmlElement.SetAttribute("SpecifyId", specifyId.ToString());
		xmlElement.SetAttribute("ShowCamp", showCamp.ToString());
		xmlElement.SetAttribute("IsRandom", IsRandom.ToString());
		xmlElement.SetAttribute("Guardradius", Guardradius.ToString());
		xmlElement.SetAttribute("expand_skill", expandSkill.ToString());
		xmlElement.SetAttribute("PreDeploymentDisplay", PreDeploymentDisplay.ToString());
		if (RandomIdList != null)
		{
			XmlElement xmlElement6 = JLAKIDBEJPC.CreateElement("RandomIds");
			xmlElement.AppendChild(xmlElement6);
			for (int j = 0; j < RandomIdList.Count; j++)
			{
				XmlElement xmlElement7 = JLAKIDBEJPC.CreateElement("RandomId");
				xmlElement7.SetAttribute("ID", RandomIdList.get_Item(j).ToString());
				xmlElement6.AppendChild(xmlElement7);
			}
		}
		if (RandomWeight != null)
		{
			XmlElement xmlElement8 = JLAKIDBEJPC.CreateElement("RandomWeights");
			xmlElement.AppendChild(xmlElement8);
			for (int k = 0; k < RandomWeight.Count; k++)
			{
				XmlElement xmlElement9 = JLAKIDBEJPC.CreateElement("RandomWeight");
				xmlElement9.SetAttribute("Weight", RandomIdList.get_Item(k).ToString());
				xmlElement8.AppendChild(xmlElement9);
			}
		}
		return xmlElement;
	}

	public void LPGHBBNLIFA(EnemyElement FEEFMPNHIOM)
	{
		ID = FEEFMPNHIOM.ID;
		GroupIDs = FEEFMPNHIOM.GroupIDs;
		ExpandWaveIDs = FEEFMPNHIOM.ExpandWaveIDs;
		myRotation = FEEFMPNHIOM.myRotation;
		m_BornGunType = FEEFMPNHIOM.m_BornGunType;
		gridId = FEEFMPNHIOM.gridId;
		isMulti = FEEFMPNHIOM.isMulti;
		isForbidStageBalance = FEEFMPNHIOM.isForbidStageBalance;
		isBonusMonster = FEEFMPNHIOM.isBonusMonster;
		showDeadCamera = FEEFMPNHIOM.showDeadCamera;
		modification = FEEFMPNHIOM.modification;
		deadPerformance = FEEFMPNHIOM.deadPerformance;
		ShowBossBloodBar = FEEFMPNHIOM.ShowBossBloodBar;
		mTargetTag = FEEFMPNHIOM.mTargetTag;
		specifyId = FEEFMPNHIOM.specifyId;
		elementId = FEEFMPNHIOM.elementId;
		showCamp = FEEFMPNHIOM.showCamp;
		IsRandom = FEEFMPNHIOM.IsRandom;
		RandomIdList = FEEFMPNHIOM.RandomIdList;
		RandomWeight = FEEFMPNHIOM.RandomWeight;
		Guardradius = FEEFMPNHIOM.Guardradius;
		expandSkill = FEEFMPNHIOM.expandSkill;
		GroupName = FEEFMPNHIOM.GroupName;
		PreDeploymentDisplay = FEEFMPNHIOM.PreDeploymentDisplay;
		CBMLAIPMIAC();
		NECKPKCEBJM = new Vector3(0f, -90f, 0f);
	}

	public void PKCIKMMAODB()
	{
		if (gridId == 0)
		{
			roleObj.gameObject.SetActive(value: false);
			return;
		}
		roleObj.gameObject.SetActive(value: true);
		roleObj.transform.position = LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(gridId).DNDDFBCEICN;
		LLDKCAAJPLP.DFEPBDMJBLM(roleObj);
	}

	public Vector3 BGADNFOJNHM(Vector3 JEOBKKJDPFE)
	{
		return new Vector3(0f, JEOBKKJDPFE.y, 0f);
	}

	private void OnDestroy()
	{
		if (roleObj != null)
		{
			Object.DestroyImmediate(roleObj);
		}
	}

	public void MCEKAMGGOMD()
	{
		myRotation = BGADNFOJNHM(myRotation);
		roleObj.transform.rotation = Quaternion.Euler(myRotation + NECKPKCEBJM);
	}

	public void LPGHBBNLIFA()
	{
		List<int> nHGEGFNLHLH = new List<int> { 0 };
		List<int> kLLLGFAPOEM = new List<int> { 0 };
		Vector3 lLKOLAIIBDB = new Vector3(0f, 0f, 0f);
		EnemyElement fEEFMPNHIOM = new EnemyElement(0, nHGEGFNLHLH, kLLLGFAPOEM, lLKOLAIIBDB, 0u, ECMAFHABPNP: false, PFACFDPNEPG: false, 0u, 0u, string.Empty, JMEBDAEDDAG: false, PDNMCEHADIN.None, 0u);
		LPGHBBNLIFA(fEEFMPNHIOM);
		JBPKCCPHNCO();
		NECKPKCEBJM = new Vector3(0f, -90f, 0f);
	}

	public void CBMLAIPMIAC()
	{
		if (roleObj == null)
		{
			GameObject original = Resources.Load("InnerRes/EditorRes/EnemyEditor/Armstrong/Arrow") as GameObject;
			roleObj = Object.Instantiate(original);
			roleObj.transform.SetParent(transform);
			NECKPKCEBJM = new Vector3(0f, -90f, 0f);
			roleObj.transform.rotation = Quaternion.Euler(myRotation + NECKPKCEBJM);
			PKCIKMMAODB();
		}
	}

	public EnemyElement(int GPNEDNDNELJ, List<int> NHGEGFNLHLH, List<int> KLLLGFAPOEM, Vector3 LLKOLAIIBDB, uint HBHJPAJAFIH, bool ECMAFHABPNP, bool PFACFDPNEPG, uint AIGHFDINNGE, uint MCFEDAEHDGI, string MAPAFLOBKEF, bool JMEBDAEDDAG, PDNMCEHADIN IJBEOCDCMFB, uint LBBLICNGNMG, uint NAMCNIHPEPF = 1u, bool AJKFHCPKDPE = false, List<uint> DEILGHIOEHB = null, List<int> FNHIKEKKGHL = null, int HNMJDHNAJHL = 0, uint OHLENEGMDKB = 0u, string MHCLLDKNEPE = "EnemyGroup", bool OHGOPDHOPLN = false, bool FBBIIJALFEO = false, int LALLHIGFHDL = 0, bool OFNHDNAKNFE = false, bool ICLPBELINNO = false)
	{
		ID = GPNEDNDNELJ;
		m_BornGunType = LALLHIGFHDL;
		GroupIDs = NHGEGFNLHLH;
		ExpandWaveIDs = KLLLGFAPOEM;
		myRotation = LLKOLAIIBDB;
		gridId = HBHJPAJAFIH;
		isForbidStageBalance = OFNHDNAKNFE;
		isBonusMonster = ICLPBELINNO;
		isMulti = PFACFDPNEPG;
		showDeadCamera = ECMAFHABPNP;
		modification = AIGHFDINNGE;
		deadPerformance = MCFEDAEHDGI;
		specifyId = MAPAFLOBKEF;
		elementId = NAMCNIHPEPF;
		ShowBossBloodBar = JMEBDAEDDAG;
		mTargetTag = IJBEOCDCMFB;
		showCamp = LBBLICNGNMG;
		IsRandom = AJKFHCPKDPE;
		RandomIdList = DEILGHIOEHB;
		RandomWeight = FNHIKEKKGHL;
		Guardradius = HNMJDHNAJHL;
		expandSkill = OHLENEGMDKB;
		GroupName = MHCLLDKNEPE;
		ShowKill = OHGOPDHOPLN;
		PreDeploymentDisplay = FBBIIJALFEO;
		NECKPKCEBJM = new Vector3(0f, -90f, 0f);
	}

	public void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
		gridId = OGCDMPENHOI;
		PKCIKMMAODB();
	}

	public void JBPKCCPHNCO()
	{
		Component[] componentsInParent = transform.GetComponentsInParent(typeof(EnemyGroup));
		GroupIDs.Clear();
		ExpandWaveIDs.Clear();
		if (componentsInParent == null)
		{
			GroupIDs.Add(0);
			ExpandWaveIDs.Add(0);
			return;
		}
		for (int num = componentsInParent.Length - 1; num >= 0; num--)
		{
			GroupIDs.Add((componentsInParent[num] as EnemyGroup).GroupID);
			ExpandWaveIDs.Add((componentsInParent[num] as EnemyGroup).ExpandWaveId);
		}
	}
}
