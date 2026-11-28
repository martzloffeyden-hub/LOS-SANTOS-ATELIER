// Compat.cs - one source, two ScriptHookVDotNet flavours.
// GTA V Legacy  (SHVDN 3.7 nightly): World.CreateX and Game.IsControl* are obsolete -> use Ped.Create, GTA.Input.Controls.
// GTA V Enhanced (SHVDN Enhanced 3.9): only World.CreateX and Game.IsControl* exist.
// Build for Enhanced with /define:SHVDN_ENHANCED. Signatures are identical, control indices are identical (INPUT_* index).
// Drop this file in src/, then replace calls as listed in docs/ENHANCED_PORTING.md of the Los Santos Atelier hub.
using System;
using GTA;
using GTA.Math;

namespace Atelier
{
    internal static class Compat
    {
        public static Ped CreatePed(Model model, Vector3 position, float heading)
        {
#if SHVDN_ENHANCED
            return World.CreatePed(model, position, heading);
#else
            return Ped.Create(model, position, heading);
#endif
        }

        public static Ped CreateRandomPed(Vector3 position)
        {
#if SHVDN_ENHANCED
            return World.CreateRandomPed(position);
#else
            return Ped.CreateRandom(position);
#endif
        }

        public static Vehicle CreateVehicle(Model model, Vector3 position, float heading)
        {
#if SHVDN_ENHANCED
            return World.CreateVehicle(model, position, heading);
#else
            return Vehicle.Create(model, position, heading);
#endif
        }

        public static Prop CreateProp(Model model, Vector3 position, bool dynamic, bool placeOnGround)
        {
#if SHVDN_ENHANCED
            return World.CreateProp(model, position, dynamic, placeOnGround);
#else
            return Prop.Create(model, position, dynamic, placeOnGround);
#endif
        }

        public static Prop CreateProp(Model model, Vector3 position, Vector3 rotation, bool dynamic, bool placeOnGround)
        {
#if SHVDN_ENHANCED
            return World.CreateProp(model, position, rotation, dynamic, placeOnGround);
#else
            return Prop.Create(model, position, rotation, dynamic, placeOnGround);
#endif
        }

        public static Blip CreateBlip(Vector3 position)
        {
#if SHVDN_ENHANCED
            return World.CreateBlip(position);
#else
            return Blip.Create(position);
#endif
        }

        public static Blip CreateBlip(Vector3 position, float radius)
        {
#if SHVDN_ENHANCED
            return World.CreateBlip(position, radius);
#else
            return Blip.Create(position, radius);
#endif
        }

        // Controls: pass the game's INPUT_* index, e.g. (int)ControlAction.VehicleDuck = 73 (same numbers in GTA.Control).
        // Careful: in SHVDN, Game.IsControlJustPressed reads the DISABLED state (= Controls.IsDisabledControlJustPressed),
        // Game.IsEnabledControlJustPressed reads the normal state (= Controls.IsControlJustPressed).
        public static bool JustPressed(int control)
        {
#if SHVDN_ENHANCED
            return Game.IsEnabledControlJustPressed((Control)control);
#else
            return GTA.Input.Controls.IsControlJustPressed(GTA.Input.ControlType.PlayerControl, (GTA.Input.ControlAction)control);
#endif
        }

        public static bool DisabledJustPressed(int control)
        {
#if SHVDN_ENHANCED
            return Game.IsControlJustPressed((Control)control);
#else
            return GTA.Input.Controls.IsDisabledControlJustPressed(GTA.Input.ControlType.PlayerControl, (GTA.Input.ControlAction)control);
#endif
        }

        public static bool DisabledPressed(int control)
        {
#if SHVDN_ENHANCED
            return Game.IsControlPressed((Control)control);
#else
            return GTA.Input.Controls.IsDisabledControlPressed(GTA.Input.ControlType.PlayerControl, (GTA.Input.ControlAction)control);
#endif
        }

        public static float DisabledNormal(int control)
        {
#if SHVDN_ENHANCED
            return Game.GetDisabledControlValueNormalized((Control)control);
#else
            return GTA.Input.Controls.GetDisabledControlNormal(GTA.Input.ControlType.PlayerControl, (GTA.Input.ControlAction)control);
#endif
        }

        // relatedActions = third argument of the DISABLE_CONTROL_ACTION native; kept exact on both editions.
        public static void DisableThisFrame(int control, bool relatedActions)
        {
#if SHVDN_ENHANCED
            GTA.Native.Function.Call(GTA.Native.Hash.DISABLE_CONTROL_ACTION, 0, control, relatedActions);
#else
            GTA.Input.Controls.DisableControlActionThisFrame(GTA.Input.ControlType.PlayerControl, (GTA.Input.ControlAction)control, relatedActions);
#endif
        }
    }
}
