using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum AnnivStatNpcDialogType
{
	AnnivStatNpcDialogTypeInvalid,
	AnnivStatNpcDialogTypeWorldMapNpc,
	AnnivStatNpcDialogTypeTaskPassBy,
	AnnivStatNpcDialogTypeTaskNpc
}
