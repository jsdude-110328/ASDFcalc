open ASDFcalc
open System

let matcher (cmd: string option) (arr: string array) =
    match cmd with
    | Some "help" -> printfn ""
    | Some "fibbo" when arr.Length = 2 -> PrintCli.fibbo_fact arr[1] "fibbo"
    | Some "fact" when arr.Length = 2 -> PrintCli.fibbo_fact arr[1] "fact"
    | Some "npr" when arr.Length = 3 -> PrintCli.npr_ncr arr[1] arr[2] "npr"
    | _ -> printfn "유효하지 않은 명령어입니다. help를 눌러 도움말을 출력하세요."

let rec mainLoop () =
    match Console.ReadLine() with
    | null ->
        printfn "오류가 발생해 프로그램을 종료합니다."
        0
    | line ->
        let input = line.Split(Array.empty<char>, StringSplitOptions.RemoveEmptyEntries)
        let command = input |> Array.tryHead |> Option.map (fun s -> s.ToLowerInvariant())

        match command with
        | Some "q" -> 0
        | _ ->
            matcher command input
            mainLoop ()

[<EntryPoint>]
let main _argv =
    printfn "ASDFcalc에 오신 것을 환영합니다. help를 눌러 도움말을 출력하세요."
    mainLoop ()
