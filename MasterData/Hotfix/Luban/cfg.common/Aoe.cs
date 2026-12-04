using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class Aoe : BeanBase
{
	public readonly int Id;

	public readonly int BehaviorGroup;

	public readonly List<int> AoeTagList;

	public readonly int PoiNotDestory;

	public readonly int UseTeamColor;

	public readonly int AoeEffectIndex;

	public readonly List<int> EffectBindMode;

	public readonly int AoeHitEffect;

	public readonly int SocketNameIndex;

	public readonly int AtmosphereEffectIndex;

	public readonly int AtmosphereEffectShowType;

	public readonly int AtmosphereEffectEntityChooseType;

	public readonly string AtmosphereEffectOwnerSocket;

	public readonly List<int> AtmosphereEffectOffset;

	public readonly int AoeRemoveEffect;

	public readonly List<int> AoeRemoveEffectBindingType;

	public readonly int Radius;

	public readonly int LifeTime;

	public readonly int TickTime;

	public readonly int MoveSpeed;

	public readonly string CreateCameraShake;

	public readonly int ShakeScale;

	public readonly int IsNeedCreateOnGourd;

	public readonly string SoundEffectFadein;

	public readonly string SoundEffectFadeout;

	public readonly string SoundEffectHit;

	public readonly int DestroyWithOwner;

	public readonly int DestroyWithCaster;

	public readonly int SpawnNumLimit;

	public readonly int OnCreate;

	public readonly List<int> OnCreateParamA;

	public readonly List<int> OnCreateParamB;

	public readonly List<string> OnCreateParamC;

	public readonly List<int> OnCreateParamD;

	public readonly int OnUpdate;

	public readonly List<int> OnUpdateParamA;

	public readonly List<int> OnUpdateParamB;

	public readonly List<string> OnUpdateParamC;

	public readonly int OnCheckRange;

	public readonly List<int> OnCheckRangeParamA;

	public readonly List<int> OnCheckRangeParamB;

	public readonly List<string> OnCheckRangeParamC;

	public readonly int OnOtherEnter;

	public readonly List<int> OnOtherEnterParamA;

	public readonly List<int> OnOtherEnterParamB;

	public readonly List<string> OnOtherEnterParamC;

	public readonly int OnOtherExit;

	public readonly List<int> OnOtherExitParamA;

	public readonly List<int> OnOtherExitParamB;

	public readonly List<string> OnOtherExitParamC;

	public readonly int OnTween;

	public readonly List<int> OnTweenParamA;

	public readonly List<int> OnTweenParamB;

	public readonly List<string> OnTweenParamC;

	public readonly int OnTick;

	public readonly List<int> OnTickParamA;

	public readonly List<int> OnTickParamB;

	public readonly List<string> OnTickParamC;

	public readonly int OnRemove;

	public readonly List<int> OnRemoveParamA;

	public readonly List<int> OnRemoveParamB;

	public readonly List<string> OnRemoveParamC;

	public const int __ID__ = 1183328084;

	public Aoe(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		BehaviorGroup = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		AoeTagList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			AoeTagList.Add(item);
		}
		PoiNotDestory = _buf.ReadInt();
		UseTeamColor = _buf.ReadInt();
		AoeEffectIndex = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectBindMode = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			EffectBindMode.Add(item2);
		}
		AoeHitEffect = _buf.ReadInt();
		SocketNameIndex = _buf.ReadInt();
		AtmosphereEffectIndex = _buf.ReadInt();
		AtmosphereEffectShowType = _buf.ReadInt();
		AtmosphereEffectEntityChooseType = _buf.ReadInt();
		AtmosphereEffectOwnerSocket = _buf.ReadString();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		AtmosphereEffectOffset = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			AtmosphereEffectOffset.Add(item3);
		}
		AoeRemoveEffect = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		AoeRemoveEffectBindingType = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			AoeRemoveEffectBindingType.Add(item4);
		}
		Radius = _buf.ReadInt();
		LifeTime = _buf.ReadInt();
		TickTime = _buf.ReadInt();
		MoveSpeed = _buf.ReadInt();
		CreateCameraShake = _buf.ReadString();
		ShakeScale = _buf.ReadInt();
		IsNeedCreateOnGourd = _buf.ReadInt();
		SoundEffectFadein = _buf.ReadString();
		SoundEffectFadeout = _buf.ReadString();
		SoundEffectHit = _buf.ReadString();
		DestroyWithOwner = _buf.ReadInt();
		DestroyWithCaster = _buf.ReadInt();
		SpawnNumLimit = _buf.ReadInt();
		OnCreate = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCreateParamA = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			OnCreateParamA.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCreateParamB = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			OnCreateParamB.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCreateParamC = new List<string>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			string item7 = _buf.ReadString();
			OnCreateParamC.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCreateParamD = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			OnCreateParamD.Add(item8);
		}
		OnUpdate = _buf.ReadInt();
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnUpdateParamA = new List<int>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int item9 = _buf.ReadInt();
			OnUpdateParamA.Add(item9);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnUpdateParamB = new List<int>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int item10 = _buf.ReadInt();
			OnUpdateParamB.Add(item10);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnUpdateParamC = new List<string>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			string item11 = _buf.ReadString();
			OnUpdateParamC.Add(item11);
		}
		OnCheckRange = _buf.ReadInt();
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCheckRangeParamA = new List<int>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			int item12 = _buf.ReadInt();
			OnCheckRangeParamA.Add(item12);
		}
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCheckRangeParamB = new List<int>(num19);
		for (int num20 = 0; num20 < num19; num20++)
		{
			int item13 = _buf.ReadInt();
			OnCheckRangeParamB.Add(item13);
		}
		int num21 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCheckRangeParamC = new List<string>(num21);
		for (int num22 = 0; num22 < num21; num22++)
		{
			string item14 = _buf.ReadString();
			OnCheckRangeParamC.Add(item14);
		}
		OnOtherEnter = _buf.ReadInt();
		int num23 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnOtherEnterParamA = new List<int>(num23);
		for (int num24 = 0; num24 < num23; num24++)
		{
			int item15 = _buf.ReadInt();
			OnOtherEnterParamA.Add(item15);
		}
		int num25 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnOtherEnterParamB = new List<int>(num25);
		for (int num26 = 0; num26 < num25; num26++)
		{
			int item16 = _buf.ReadInt();
			OnOtherEnterParamB.Add(item16);
		}
		int num27 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnOtherEnterParamC = new List<string>(num27);
		for (int num28 = 0; num28 < num27; num28++)
		{
			string item17 = _buf.ReadString();
			OnOtherEnterParamC.Add(item17);
		}
		OnOtherExit = _buf.ReadInt();
		int num29 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnOtherExitParamA = new List<int>(num29);
		for (int num30 = 0; num30 < num29; num30++)
		{
			int item18 = _buf.ReadInt();
			OnOtherExitParamA.Add(item18);
		}
		int num31 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnOtherExitParamB = new List<int>(num31);
		for (int num32 = 0; num32 < num31; num32++)
		{
			int item19 = _buf.ReadInt();
			OnOtherExitParamB.Add(item19);
		}
		int num33 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnOtherExitParamC = new List<string>(num33);
		for (int num34 = 0; num34 < num33; num34++)
		{
			string item20 = _buf.ReadString();
			OnOtherExitParamC.Add(item20);
		}
		OnTween = _buf.ReadInt();
		int num35 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnTweenParamA = new List<int>(num35);
		for (int num36 = 0; num36 < num35; num36++)
		{
			int item21 = _buf.ReadInt();
			OnTweenParamA.Add(item21);
		}
		int num37 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnTweenParamB = new List<int>(num37);
		for (int num38 = 0; num38 < num37; num38++)
		{
			int item22 = _buf.ReadInt();
			OnTweenParamB.Add(item22);
		}
		int num39 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnTweenParamC = new List<string>(num39);
		for (int num40 = 0; num40 < num39; num40++)
		{
			string item23 = _buf.ReadString();
			OnTweenParamC.Add(item23);
		}
		OnTick = _buf.ReadInt();
		int num41 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnTickParamA = new List<int>(num41);
		for (int num42 = 0; num42 < num41; num42++)
		{
			int item24 = _buf.ReadInt();
			OnTickParamA.Add(item24);
		}
		int num43 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnTickParamB = new List<int>(num43);
		for (int num44 = 0; num44 < num43; num44++)
		{
			int item25 = _buf.ReadInt();
			OnTickParamB.Add(item25);
		}
		int num45 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnTickParamC = new List<string>(num45);
		for (int num46 = 0; num46 < num45; num46++)
		{
			string item26 = _buf.ReadString();
			OnTickParamC.Add(item26);
		}
		OnRemove = _buf.ReadInt();
		int num47 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnRemoveParamA = new List<int>(num47);
		for (int num48 = 0; num48 < num47; num48++)
		{
			int item27 = _buf.ReadInt();
			OnRemoveParamA.Add(item27);
		}
		int num49 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnRemoveParamB = new List<int>(num49);
		for (int num50 = 0; num50 < num49; num50++)
		{
			int item28 = _buf.ReadInt();
			OnRemoveParamB.Add(item28);
		}
		int num51 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnRemoveParamC = new List<string>(num51);
		for (int num52 = 0; num52 < num51; num52++)
		{
			string item29 = _buf.ReadString();
			OnRemoveParamC.Add(item29);
		}
	}

	public static Aoe DeserializeAoe(ByteBuf _buf)
	{
		return new Aoe(_buf);
	}

	public override int GetTypeId()
	{
		return 1183328084;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",behaviorGroup:" + BehaviorGroup + ",aoeTagList:" + StringUtil.CollectionToString(AoeTagList) + ",poiNotDestory:" + PoiNotDestory + ",UseTeamColor:" + UseTeamColor + ",aoeEffectIndex:" + AoeEffectIndex + ",effectBindMode:" + StringUtil.CollectionToString(EffectBindMode) + ",aoeHitEffect:" + AoeHitEffect + ",socketNameIndex:" + SocketNameIndex + ",AtmosphereEffectIndex:" + AtmosphereEffectIndex + ",AtmosphereEffectShowType:" + AtmosphereEffectShowType + ",AtmosphereEffectEntityChooseType:" + AtmosphereEffectEntityChooseType + ",AtmosphereEffectOwnerSocket:" + AtmosphereEffectOwnerSocket + ",AtmosphereEffectOffset:" + StringUtil.CollectionToString(AtmosphereEffectOffset) + ",aoeRemoveEffect:" + AoeRemoveEffect + ",aoeRemoveEffectBindingType:" + StringUtil.CollectionToString(AoeRemoveEffectBindingType) + ",radius:" + Radius + ",lifeTime:" + LifeTime + ",tickTime:" + TickTime + ",moveSpeed:" + MoveSpeed + ",CreateCameraShake:" + CreateCameraShake + ",shakeScale:" + ShakeScale + ",IsNeedCreateOnGourd:" + IsNeedCreateOnGourd + ",SoundEffectFadein:" + SoundEffectFadein + ",SoundEffectFadeout:" + SoundEffectFadeout + ",SoundEffectHit:" + SoundEffectHit + ",DestroyWithOwner:" + DestroyWithOwner + ",DestroyWithCaster:" + DestroyWithCaster + ",SpawnNumLimit:" + SpawnNumLimit + ",onCreate:" + OnCreate + ",onCreateParamA:" + StringUtil.CollectionToString(OnCreateParamA) + ",onCreateParamB:" + StringUtil.CollectionToString(OnCreateParamB) + ",onCreateParamC:" + StringUtil.CollectionToString(OnCreateParamC) + ",onCreateParamD:" + StringUtil.CollectionToString(OnCreateParamD) + ",onUpdate:" + OnUpdate + ",onUpdateParamA:" + StringUtil.CollectionToString(OnUpdateParamA) + ",onUpdateParamB:" + StringUtil.CollectionToString(OnUpdateParamB) + ",onUpdateParamC:" + StringUtil.CollectionToString(OnUpdateParamC) + ",onCheckRange:" + OnCheckRange + ",onCheckRangeParamA:" + StringUtil.CollectionToString(OnCheckRangeParamA) + ",onCheckRangeParamB:" + StringUtil.CollectionToString(OnCheckRangeParamB) + ",onCheckRangeParamC:" + StringUtil.CollectionToString(OnCheckRangeParamC) + ",onOtherEnter:" + OnOtherEnter + ",onOtherEnterParamA:" + StringUtil.CollectionToString(OnOtherEnterParamA) + ",onOtherEnterParamB:" + StringUtil.CollectionToString(OnOtherEnterParamB) + ",onOtherEnterParamC:" + StringUtil.CollectionToString(OnOtherEnterParamC) + ",onOtherExit:" + OnOtherExit + ",onOtherExitParamA:" + StringUtil.CollectionToString(OnOtherExitParamA) + ",onOtherExitParamB:" + StringUtil.CollectionToString(OnOtherExitParamB) + ",onOtherExitParamC:" + StringUtil.CollectionToString(OnOtherExitParamC) + ",onTween:" + OnTween + ",onTweenParamA:" + StringUtil.CollectionToString(OnTweenParamA) + ",onTweenParamB:" + StringUtil.CollectionToString(OnTweenParamB) + ",onTweenParamC:" + StringUtil.CollectionToString(OnTweenParamC) + ",onTick:" + OnTick + ",onTickParamA:" + StringUtil.CollectionToString(OnTickParamA) + ",onTickParamB:" + StringUtil.CollectionToString(OnTickParamB) + ",onTickParamC:" + StringUtil.CollectionToString(OnTickParamC) + ",onRemove:" + OnRemove + ",onRemoveParamA:" + StringUtil.CollectionToString(OnRemoveParamA) + ",onRemoveParamB:" + StringUtil.CollectionToString(OnRemoveParamB) + ",onRemoveParamC:" + StringUtil.CollectionToString(OnRemoveParamC) + ",}";
	}
}
