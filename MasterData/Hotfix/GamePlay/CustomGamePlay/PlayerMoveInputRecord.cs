using System;
using System.IO;
using CSnap.Math;

namespace CustomGamePlay;

[Serializable]
public class PlayerMoveInputRecord : IGameRecordEntry
{
	public float2 InputAxisMove;

	public float2 InputAxisRotate;

	public uint SkillVersionNum;

	public int InputButtonMaskValue;

	public bool IsStartJump;

	public bool IsStartDash;

	public bool IsLAutoDash;

	public bool IsRAutoDash;

	public bool IsCrouchInput;

	public bool IsGallop;

	public bool IsAutoRun;

	public bool isBigSkillAbilityBtnDown;

	public bool isBigSkillAbilityBtnPress;

	public bool isBigSkillAbilityBtnUp;

	public bool isBigSkillAbilityCancel;

	public void Write(BinaryWriter binaryWriter)
	{
		binaryWriter.Write(InputAxisMove.x);
		binaryWriter.Write(InputAxisMove.y);
		binaryWriter.Write(InputAxisRotate.x);
		binaryWriter.Write(InputAxisRotate.y);
		binaryWriter.Write(SkillVersionNum);
		binaryWriter.Write(InputButtonMaskValue);
		binaryWriter.Write(IsStartJump);
		binaryWriter.Write(IsStartDash);
		binaryWriter.Write(IsLAutoDash);
		binaryWriter.Write(IsRAutoDash);
		binaryWriter.Write(IsCrouchInput);
		binaryWriter.Write(IsGallop);
		binaryWriter.Write(IsAutoRun);
		binaryWriter.Write(isBigSkillAbilityBtnDown);
		binaryWriter.Write(isBigSkillAbilityBtnPress);
		binaryWriter.Write(isBigSkillAbilityBtnUp);
		binaryWriter.Write(isBigSkillAbilityCancel);
	}

	public void Read(BinaryReader binaryReader)
	{
		InputAxisMove.x = binaryReader.ReadSingle();
		InputAxisMove.y = binaryReader.ReadSingle();
		InputAxisRotate.x = binaryReader.ReadSingle();
		InputAxisRotate.y = binaryReader.ReadSingle();
		SkillVersionNum = binaryReader.ReadUInt32();
		InputButtonMaskValue = binaryReader.ReadInt32();
		IsStartJump = binaryReader.ReadBoolean();
		IsStartDash = binaryReader.ReadBoolean();
		IsLAutoDash = binaryReader.ReadBoolean();
		IsRAutoDash = binaryReader.ReadBoolean();
		IsCrouchInput = binaryReader.ReadBoolean();
		IsGallop = binaryReader.ReadBoolean();
		IsAutoRun = binaryReader.ReadBoolean();
		isBigSkillAbilityBtnDown = binaryReader.ReadBoolean();
		isBigSkillAbilityBtnPress = binaryReader.ReadBoolean();
		isBigSkillAbilityBtnUp = binaryReader.ReadBoolean();
		isBigSkillAbilityCancel = binaryReader.ReadBoolean();
	}

	public void PopulateData(PlayerInputComponent moveInputComponent)
	{
		InputAxisMove = moveInputComponent.InputAxisMove;
		InputAxisRotate = moveInputComponent.InputAxisRotate;
		SkillVersionNum = moveInputComponent.SkillVersionNum;
		InputButtonMaskValue = moveInputComponent.InputButtonMaskValue;
		IsStartJump = moveInputComponent.IsStartJump;
		IsStartDash = moveInputComponent.IsStartDash;
		IsLAutoDash = moveInputComponent.IsLAutoDash;
		IsRAutoDash = moveInputComponent.IsRAutoDash;
		IsCrouchInput = moveInputComponent.IsCrouchInput;
		IsGallop = moveInputComponent.IsGallop;
		IsAutoRun = moveInputComponent.IsAutoRun;
		isBigSkillAbilityBtnDown = moveInputComponent.isBigSkillAbilityBtnDown;
		isBigSkillAbilityBtnPress = moveInputComponent.isBigSkillAbilityBtnPress;
		isBigSkillAbilityBtnUp = moveInputComponent.isBigSkillAbilityBtnUp;
		isBigSkillAbilityCancel = moveInputComponent.isBigSkillAbilityCancel;
	}

	public void PushData(ref PlayerInputComponent moveInputComponent)
	{
		moveInputComponent.InputAxisMove = InputAxisMove;
		moveInputComponent.InputAxisRotate = InputAxisRotate;
		moveInputComponent.SkillVersionNum = SkillVersionNum;
		moveInputComponent.InputButtonMaskValue = InputButtonMaskValue;
		moveInputComponent.IsStartJump = IsStartJump;
		moveInputComponent.IsStartDash = IsStartDash;
		moveInputComponent.IsLAutoDash = IsLAutoDash;
		moveInputComponent.IsRAutoDash = IsRAutoDash;
		moveInputComponent.IsCrouchInput = IsCrouchInput;
		moveInputComponent.IsGallop = IsGallop;
		moveInputComponent.IsAutoRun = IsAutoRun;
		moveInputComponent.isBigSkillAbilityBtnDown = isBigSkillAbilityBtnDown;
		moveInputComponent.isBigSkillAbilityBtnPress = isBigSkillAbilityBtnPress;
		moveInputComponent.isBigSkillAbilityBtnUp = isBigSkillAbilityBtnUp;
		moveInputComponent.isBigSkillAbilityCancel = isBigSkillAbilityCancel;
	}

	public void Reset()
	{
		InputAxisMove = float2.zero;
		InputAxisRotate = float2.zero;
		SkillVersionNum = 0u;
		InputButtonMaskValue = 0;
		IsStartJump = false;
		IsStartDash = false;
		IsLAutoDash = false;
		IsRAutoDash = false;
		IsCrouchInput = false;
		IsGallop = false;
		IsAutoRun = false;
		isBigSkillAbilityBtnDown = false;
		isBigSkillAbilityBtnPress = false;
		isBigSkillAbilityBtnUp = false;
		isBigSkillAbilityCancel = false;
	}
}
