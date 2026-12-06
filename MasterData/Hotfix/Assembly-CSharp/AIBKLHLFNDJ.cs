using AVG3DSystem;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class AIBKLHLFNDJ : PlayableBehaviour
{
	private PlayableDirector DGHDEHALJAN;

	private RotationConstraint GDGABKKDCOA;

	private bool FEAIOLIIGFO;

	public bool HDCJHJNLHKE;

	public float LBGGFJKPIOM;

	public bool BBAEINGBDGC;

	public float ALFKIOHPEFP;

	public bool EOCICMOJEGJ;

	public float PEBLPPBGPMD;

	private bool ABDAGEMJLJF;

	private float AHHLPGBHKKH;

	private bool ENKBAOAKIED;

	private Vector3 KAGHIEALJIN;

	private Vector3 FBDELAABKLA;

	private Axis IEDAJMGEKBB;

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		DGHDEHALJAN = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
	}

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		base.PrepareFrame(GJIMKFDJNAL, CBJNHMPKKCN);
		GDGABKKDCOA = IOMJJOIODFH as RotationConstraint;
		if (GDGABKKDCOA == null)
		{
			return;
		}
		if (!FEAIOLIIGFO)
		{
			ABDAGEMJLJF = GDGABKKDCOA.constraintActive;
			AHHLPGBHKKH = GDGABKKDCOA.weight;
			ENKBAOAKIED = GDGABKKDCOA.locked;
			KAGHIEALJIN = GDGABKKDCOA.rotationAtRest;
			FBDELAABKLA = GDGABKKDCOA.rotationOffset;
			IEDAJMGEKBB = GDGABKKDCOA.rotationAxis;
			if (!IEDAJMGEKBB.HasFlag(Axis.X))
			{
				HDCJHJNLHKE = true;
				LBGGFJKPIOM = GDGABKKDCOA.transform.eulerAngles.x;
			}
			if (!IEDAJMGEKBB.HasFlag(Axis.Y))
			{
				BBAEINGBDGC = true;
				ALFKIOHPEFP = GDGABKKDCOA.transform.eulerAngles.y;
			}
			if (!IEDAJMGEKBB.HasFlag(Axis.Z))
			{
				EOCICMOJEGJ = true;
				PEBLPPBGPMD = GDGABKKDCOA.transform.eulerAngles.z;
			}
			FEAIOLIIGFO = true;
		}
		int inputCount = GJIMKFDJNAL.GetInputCount();
		bool flag = false;
		bool constraintActive = false;
		float num = 0f;
		bool locked = false;
		Vector3 vector = default;
		Vector3 vector2 = default;
		Axis rotationAxis = Axis.None;
		float num2 = 0f;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = GJIMKFDJNAL.GetInputWeight(i);
			AVG3DRotationConstraintBehaviour behaviour = ((ScriptPlayable<AVG3DRotationConstraintBehaviour>)GJIMKFDJNAL.GetInput(i)).GetBehaviour();
			if (inputWeight > 0f)
			{
				constraintActive = behaviour.ConstraintActive;
				locked = behaviour.Locked;
				rotationAxis = behaviour.RotationAxis;
			}
			else
			{
				flag = true;
				constraintActive = ABDAGEMJLJF;
				locked = ENKBAOAKIED;
				rotationAxis = IEDAJMGEKBB;
			}
			num += behaviour.Weight * inputWeight;
			vector += behaviour.RotationAtRest * inputWeight;
			vector2 += behaviour.RotationOffset * inputWeight;
			num2 += inputWeight;
		}
		float num3 = 1f - num2;
		if (!(GDGABKKDCOA != null))
		{
			return;
		}
		GDGABKKDCOA.constraintActive = constraintActive;
		GDGABKKDCOA.weight = num + AHHLPGBHKKH * num3;
		GDGABKKDCOA.locked = locked;
		GDGABKKDCOA.rotationAtRest = vector + KAGHIEALJIN * num3;
		GDGABKKDCOA.rotationOffset = vector2 + FBDELAABKLA * num3;
		GDGABKKDCOA.rotationAxis = Axis.None;
		GDGABKKDCOA.rotationAxis = rotationAxis;
		if (flag)
		{
			Vector3 eulerAngles = GDGABKKDCOA.transform.eulerAngles;
			if (HDCJHJNLHKE)
			{
				eulerAngles.x = LBGGFJKPIOM;
			}
			if (BBAEINGBDGC)
			{
				eulerAngles.y = ALFKIOHPEFP;
			}
			if (EOCICMOJEGJ)
			{
				eulerAngles.z = PEBLPPBGPMD;
			}
			GDGABKKDCOA.transform.eulerAngles = eulerAngles;
		}
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		FEAIOLIIGFO = false;
		if (!(GDGABKKDCOA == null))
		{
			GDGABKKDCOA.constraintActive = ABDAGEMJLJF;
			GDGABKKDCOA.weight = AHHLPGBHKKH;
			GDGABKKDCOA.locked = ENKBAOAKIED;
			GDGABKKDCOA.rotationAtRest = KAGHIEALJIN;
			GDGABKKDCOA.rotationOffset = FBDELAABKLA;
			GDGABKKDCOA.rotationAxis = Axis.None;
			GDGABKKDCOA.rotationAxis = IEDAJMGEKBB;
			Vector3 eulerAngles = GDGABKKDCOA.transform.eulerAngles;
			if (HDCJHJNLHKE)
			{
				eulerAngles.x = LBGGFJKPIOM;
			}
			if (BBAEINGBDGC)
			{
				eulerAngles.y = ALFKIOHPEFP;
			}
			if (EOCICMOJEGJ)
			{
				eulerAngles.z = PEBLPPBGPMD;
			}
			GDGABKKDCOA.transform.eulerAngles = eulerAngles;
		}
	}
}
