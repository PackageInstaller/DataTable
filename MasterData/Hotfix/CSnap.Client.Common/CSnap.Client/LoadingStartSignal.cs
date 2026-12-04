using System;
using ProtoCsmsg;

namespace CSnap.Client;

public class LoadingStartSignal : ASignal<Action, SC_AllowJoinBattle, int>
{
}
