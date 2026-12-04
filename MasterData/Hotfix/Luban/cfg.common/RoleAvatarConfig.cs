using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class RoleAvatarConfig : BeanBase
{
	public readonly int Id;

	public readonly int Name;

	public readonly string Camp;

	public readonly string Fpassetname;

	public readonly string Tpassetname;

	public readonly int AvatarScaling;

	public readonly string Lobbyassetname;

	public readonly int SIcon;

	public readonly int LScon;

	public readonly int CircleIcon;

	public readonly int MatchIcon;

	public readonly int MatchCardGreen;

	public readonly int MatchCardBlack;

	public readonly int RoleCard;

	public readonly int RoleLdCard;

	public readonly string CardImLdage;

	public readonly string HumanAnim;

	public readonly string HumanAnim3P;

	public readonly string ShowAnim;

	public readonly string SkillAnim;

	public readonly string OverrideChaAnim;

	public readonly string AnimCurve;

	public readonly string PermanentVFXSocket;

	public readonly int PermanentVFXAsset1P;

	public readonly int PermanentVFXAsset3P;

	public readonly Dictionary<string, int> LobbyIdleWeight;

	public readonly string GallopVFXSocket;

	public readonly int GallopVFXAsset1P;

	public readonly int GallopVFXAsset3P;

	public const int __ID__ = 1983876948;

	public RoleAvatarConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Name = _buf.ReadInt();
		Camp = _buf.ReadString();
		Fpassetname = _buf.ReadString();
		Tpassetname = _buf.ReadString();
		AvatarScaling = _buf.ReadInt();
		Lobbyassetname = _buf.ReadString();
		SIcon = _buf.ReadInt();
		LScon = _buf.ReadInt();
		CircleIcon = _buf.ReadInt();
		MatchIcon = _buf.ReadInt();
		MatchCardGreen = _buf.ReadInt();
		MatchCardBlack = _buf.ReadInt();
		RoleCard = _buf.ReadInt();
		RoleLdCard = _buf.ReadInt();
		CardImLdage = _buf.ReadString();
		HumanAnim = _buf.ReadString();
		HumanAnim3P = _buf.ReadString();
		ShowAnim = _buf.ReadString();
		SkillAnim = _buf.ReadString();
		OverrideChaAnim = _buf.ReadString();
		AnimCurve = _buf.ReadString();
		PermanentVFXSocket = _buf.ReadString();
		PermanentVFXAsset1P = _buf.ReadInt();
		PermanentVFXAsset3P = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		LobbyIdleWeight = new Dictionary<string, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			string key = _buf.ReadString();
			int value = _buf.ReadInt();
			LobbyIdleWeight.Add(key, value);
		}
		GallopVFXSocket = _buf.ReadString();
		GallopVFXAsset1P = _buf.ReadInt();
		GallopVFXAsset3P = _buf.ReadInt();
	}

	public static RoleAvatarConfig DeserializeRoleAvatarConfig(ByteBuf _buf)
	{
		return new RoleAvatarConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1983876948;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",camp:" + Camp + ",fpassetname:" + Fpassetname + ",tpassetname:" + Tpassetname + ",avatarScaling:" + AvatarScaling + ",lobbyassetname:" + Lobbyassetname + ",SIcon:" + SIcon + ",LScon:" + LScon + ",CircleIcon:" + CircleIcon + ",MatchIcon:" + MatchIcon + ",MatchCardGreen:" + MatchCardGreen + ",MatchCardBlack:" + MatchCardBlack + ",roleCard:" + RoleCard + ",roleLdCard:" + RoleLdCard + ",CardImLdage:" + CardImLdage + ",HumanAnim:" + HumanAnim + ",HumanAnim3P:" + HumanAnim3P + ",ShowAnim:" + ShowAnim + ",SkillAnim:" + SkillAnim + ",OverrideChaAnim:" + OverrideChaAnim + ",AnimCurve:" + AnimCurve + ",PermanentVFXSocket:" + PermanentVFXSocket + ",PermanentVFXAsset1P:" + PermanentVFXAsset1P + ",PermanentVFXAsset3P:" + PermanentVFXAsset3P + ",LobbyIdleWeight:" + StringUtil.CollectionToString(LobbyIdleWeight) + ",GallopVFXSocket:" + GallopVFXSocket + ",GallopVFXAsset1P:" + GallopVFXAsset1P + ",GallopVFXAsset3P:" + GallopVFXAsset3P + ",}";
	}
}
