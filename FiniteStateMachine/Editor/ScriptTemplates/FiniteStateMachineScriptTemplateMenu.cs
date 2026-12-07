using System;
using System.IO;
using UnityEditor;

namespace FiniteStateMachine.Editor
{
    internal static class FiniteStateMachineScriptTemplateMenu
    {
        private const string _newContextPath = "Packages/FiniteStateMachine/Editor/ScriptTemplates/Templates/NewContextScriptTemplate.cs.txt";
        private const string _newContextMenuPath = "Assets/Create/Finite State Machine/Data/Context Script";

        private const string _newCharacterPath = "Packages/FiniteStateMachine/Editor/ScriptTemplates/Templates/NewCharacterScriptTemplate.cs.txt";
        private const string _newCharacterMenuPath = "Assets/Create/Finite State Machine/Character/Character Script";
        
        private const string _newStatePath = "Packages/FiniteStateMachine/Editor/ScriptTemplates/Templates/NewStateScriptTemplate.cs.txt";
        private const string _newStateMenuPath = "Assets/Create/Finite State Machine/FSM States/State Script";
        
        private const string _newStateExtendedPath = "Packages/FiniteStateMachine/Editor/ScriptTemplates/Templates/NewStateExtendedScriptTemplate.cs.txt";
        private const string _newStateExtendedMenuPath = "Assets/Create/Finite State Machine/FSM States/StateExtended Script";

        private const string _tempScriptPath = "Packages/FiniteStateMachine/Editor/ScriptTemplates/Templates/Temp/TempScriptTemplate.txt";


        // Create NewContext
        [MenuItem(_newContextMenuPath, false, 1)]
        public static void CreateContextTemplate() => ProjectWindowUtil.CreateScriptAssetFromTemplateFile(_newContextPath, "NewContext.cs");
    
        // Create NewCharacter
        [MenuItem(_newCharacterMenuPath, true)]
        public static bool ValidateCharacterTemplate() => IsValidate();

        [MenuItem(_newCharacterMenuPath, false, 1)]
        public static void CreateCharacterTemplate() => Create(_newCharacterPath, "NewCharacter.cs");

        // Create NewState
        [MenuItem(_newStateMenuPath, true)]
        public static bool ValidateStateTemplate() => IsValidate();

        [MenuItem(_newStateMenuPath, false, 1)]
        public static void CreateStateTemplate() => Create(_newStatePath, "NewState.cs");

        // Create NewStateExtended
        [MenuItem(_newStateExtendedMenuPath, true)]
        public static bool ValidateStateEntendedTemplate() => IsValidate();

        [MenuItem(_newStateExtendedMenuPath, false, 1)]
        public static void CreateStateExtendedTemplate() => Create(_newStateExtendedPath, "NewStateExtended.cs");

        private static bool IsValidate()
        {
            MonoScript selectedScript = Selection.activeObject as MonoScript;
            
            if (selectedScript == null)
                return false;

            Type targetType = selectedScript.GetClass();

            return targetType != null && typeof(IContext).IsAssignableFrom(targetType) && !targetType.IsAbstract;
        }

        private static void Create(string templatePath, string defaultNewFileName)
        {
            MonoScript selected = Selection.activeObject as MonoScript;
            
            if (selected == null)
                return;
           
            Type target = selected.GetClass();

            if (target == null || !typeof(IContext).IsAssignableFrom(target) || target.IsAbstract)
                return;

            string content = File.ReadAllText(templatePath);

            content = content.Replace("#TARGETCLASS#", target.Name);
            string tempPath = _tempScriptPath;

            File.WriteAllText(tempPath, content);
            ProjectWindowUtil.CreateScriptAssetFromTemplateFile(tempPath, defaultNewFileName);
        }
    }
}
